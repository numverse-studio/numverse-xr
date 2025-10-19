// Copyright (c) Meta Platforms, Inc. and affiliates.

using System;
using System.Collections;
using Meta.XR.Samples;
using Unity.Sentis;
using UnityEngine;

namespace PassthroughCameraSamples.MultiObjectDetection
{
    [MetaCodeSample("PassthroughCameraApiSamples-MultiObjectDetection")]
    public class SentisInferenceRunManager : MonoBehaviour
    {
        [Header("Sentis Model config")]
        [SerializeField] private Vector2Int m_inputSize = new(640, 640);
        [SerializeField] private BackendType m_backend = BackendType.CPU;
        [SerializeField] private ModelAsset m_sentisModel;
        [SerializeField] private int m_layersPerFrame = 25;
        [SerializeField] private TextAsset m_labelsAsset;
        public bool IsModelLoaded { get; private set; } = false;

        [Header("UI display references")]
        [SerializeField] private SentisInferenceUiManager m_uiInference;

        [Header("[Editor Only] Convert to Sentis")]
        public ModelAsset OnnxModel;
        [SerializeField, Range(0, 1)] private float m_iouThreshold = 0.6f;
        [SerializeField, Range(0, 1)] private float m_scoreThreshold = 0.23f;
        [Space(40)]

        private Worker m_engine;
        private IEnumerator m_schedule;
        private bool m_started = false;
        private Tensor<float> m_input;
        private int m_download_state = 0;
        private Tensor<float> m_output;
        private Tensor<int> m_labelIDs;
        private Tensor<float> m_pullOutput;
        private Tensor<int> m_pullLabelIDs;
        private bool m_isWaiting = false;

        #region Unity Functions
        private IEnumerator Start()
        {
            // Breve espera para que la UI inicialice
            yield return new WaitForSeconds(0.05f);

            m_uiInference.SetLabels(m_labelsAsset);
            LoadModel();
        }

        private void Update()
        {
            InferenceUpdate();
        }

        private void OnDestroy()
        {
            if (m_schedule != null)
            {
                StopCoroutine(m_schedule);
            }

            // Limpieza de tensores y worker
            m_input?.Dispose();
            m_output?.Dispose();
            m_labelIDs?.Dispose();
            m_pullOutput?.Dispose();
            m_pullLabelIDs?.Dispose();
            m_engine?.Dispose();
        }
        #endregion

        #region Public Functions
        public void RunInference(Texture targetTexture)
        {
            // Si no hay inferencia en curso, preparar entrada y programar
            if (!m_started)
            {
                // Limpiar cualquier input previo
                m_input?.Dispose();

                // Validar textura de cámara
                if (!targetTexture)
                {
                    return;
                }

                // Actualizar preview en UI
                m_uiInference.SetDetectionCapture(targetTexture);

                // === API Sentis 2.1.3 ===
                // Crear tensor NHWC (1, H, W, C) y volcar la textura con TextureTransform
                m_input = new Tensor<float>(new TensorShape(1, m_inputSize.y, m_inputSize.x, 3));
                TextureConverter.ToTensor(targetTexture, m_input, new TextureTransform());

                // Programar ejecución por capas para no bloquear el hilo principal
                m_schedule = m_engine.ScheduleIterable(m_input);
                m_download_state = 0;
                m_started = true;
            }
        }

        public bool IsRunning()
        {
            return m_started;
        }
        #endregion

        #region Inference Functions
        private void LoadModel()
        {
            // Cargar modelo y crear Worker
            var model = ModelLoader.Load(m_sentisModel);
            Debug.Log($"Sentis model loaded correctly with iouThreshold: {m_iouThreshold} and scoreThreshold: {m_scoreThreshold}");
            m_engine = new Worker(model, m_backend);

            // Warm-up no bloqueante con la API nueva
            StartCoroutine(WarmupOnce());
        }

        private IEnumerator WarmupOnce()
        {
            // Crear textura dummy y tensor de entrada (NHWC)
            var tempTex = new Texture2D(m_inputSize.x, m_inputSize.y);
            var warmup = new Tensor<float>(new TensorShape(1, m_inputSize.y, m_inputSize.x, 3));

            // Volcar textura dummy al tensor con la firma oficial
            TextureConverter.ToTensor(tempTex, warmup, new TextureTransform());

            // Programar una pasada para precargar kernels/pesos en backend
            m_engine.Schedule(warmup);

            // Ceder 1 frame para asegurar consumo asíncrono antes de liberar
            yield return null;

            // Limpieza de recursos temporales
            warmup.Dispose();
            Destroy(tempTex);

            IsModelLoaded = true;
        }

        private void InferenceUpdate()
        {
            // Ejecutar por capas para no bloquear
            if (m_started)
            {
                try
                {
                    if (m_download_state == 0)
                    {
                        var it = 0;
                        while (m_schedule.MoveNext())
                        {
                            if (++it % m_layersPerFrame == 0)
                                return;
                        }
                        m_download_state = 1;
                    }
                    else
                    {
                        // Descarga y procesado de salidas
                        GetInferencesResults();
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Sentis error: {e.Message}");
                    m_started = false;
                }
            }
        }

        private void PollRequestOuput()
        {
            // Output 0: coordenadas
            m_pullOutput = m_engine.PeekOutput(0) as Tensor<float>;
            if (m_pullOutput != null && m_pullOutput.dataOnBackend != null)
            {
                m_pullOutput.ReadbackRequest();
                m_isWaiting = true;
            }
            else
            {
                Debug.LogError("Sentis: No data output m_output");
                m_download_state = 4;
            }
        }

        private void PollRequestLabelIDs()
        {
            // Output 1: IDs de etiquetas
            m_pullLabelIDs = m_engine.PeekOutput(1) as Tensor<int>;
            if (m_pullLabelIDs != null && m_pullLabelIDs.dataOnBackend != null)
            {
                m_pullLabelIDs.ReadbackRequest();
                m_isWaiting = true;
            }
            else
            {
                Debug.LogError("Sentis: No data output m_labelIDs");
                m_download_state = 4;
            }
        }

        private void GetInferencesResults()
        {
            // Descargar outputs en frames distintos para evitar picos
            switch (m_download_state)
            {
                case 1:
                    if (!m_isWaiting)
                    {
                        PollRequestOuput();
                    }
                    else
                    {
                        if (m_pullOutput.IsReadbackRequestDone())
                        {
                            m_output = m_pullOutput.ReadbackAndClone();
                            m_isWaiting = false;

                            if (m_output.shape[0] > 0)
                            {
                                Debug.Log("Sentis: m_output ready");
                                m_download_state = 2;
                            }
                            else
                            {
                                Debug.LogError("Sentis: m_output empty");
                                m_download_state = 4;
                            }
                        }
                    }
                    break;

                case 2:
                    if (!m_isWaiting)
                    {
                        PollRequestLabelIDs();
                    }
                    else
                    {
                        if (m_pullLabelIDs.IsReadbackRequestDone())
                        {
                            m_labelIDs = m_pullLabelIDs.ReadbackAndClone();
                            m_isWaiting = false;

                            if (m_labelIDs.shape[0] > 0)
                            {
                                Debug.Log("Sentis: m_labelIDs ready");
                                m_download_state = 3;
                            }
                            else
                            {
                                Debug.LogError("Sentis: m_labelIDs empty");
                                m_download_state = 4;
                            }
                        }
                    }
                    break;

                case 3:
                    // Dibuja bounding boxes en UI
                    m_uiInference.DrawUIBoxes(m_output, m_labelIDs, m_inputSize.x, m_inputSize.y);
                    m_download_state = 5;
                    break;

                case 4:
                    // Manejo de error en UI
                    m_uiInference.OnObjectDetectionError();
                    m_download_state = 5;
                    break;

                case 5:
                    // Fin de ciclo: limpiar y dejar listo para siguiente inferencia
                    m_download_state++;
                    m_started = false;

                    m_output?.Dispose();
                    m_output = null;

                    m_labelIDs?.Dispose();
                    m_labelIDs = null;

                    m_pullOutput?.Dispose();
                    m_pullOutput = null;

                    m_pullLabelIDs?.Dispose();
                    m_pullLabelIDs = null;

                    // Importante: si no vas a reusar el input, libéralo aquí
                    m_input?.Dispose();
                    m_input = null;
                    break;
            }
        }
        #endregion
    }
}
