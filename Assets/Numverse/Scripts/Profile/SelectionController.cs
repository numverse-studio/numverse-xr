using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SelectionController : MonoBehaviour
{
    [Header("PlayerPrefs Keys")]
    public const string KEY_SELECTED_AVATAR = "SelectedAvatar"; // "boy" | "girl"
    public const string KEY_SELECTED_GRADE = "SelectedGrade";  // 1 | 2 | 3

    [Header("Avatares")]
    [SerializeField] private AvatarCard avatarBoy;
    [SerializeField] private AvatarCard avatarGirl;

    [Header("Grados")]
    [SerializeField] private GradeButton grade1;
    [SerializeField] private GradeButton grade2;
    [SerializeField] private GradeButton grade3;

    [Header("UI")]
    [SerializeField] private Button btnContinue;
    [SerializeField] private string nextSceneName = "SCN_Board"; // cámbialo a lo que quieras

    // Estado actual
    private AvatarCard _selectedAvatar;
    private GradeButton _selectedGrade;

    private void Awake()
    {
        // Wiring de controller en runtime por si lo olvidas en Inspector
        if (avatarBoy != null) avatarBoy.controller = this;
        if (avatarGirl != null) avatarGirl.controller = this;

        if (grade1 != null) grade1.controller = this;
        if (grade2 != null) grade2.controller = this;
        if (grade3 != null) grade3.controller = this;

        if (btnContinue != null) btnContinue.onClick.AddListener(OnContinue);
    }

    private void Start()
    {
        // Estado visual inicial
        DeselectAll();

        // Preseleccionar si hay datos guardados
        TryRestoreFromPrefs();

        UpdateContinueButton();
    }

    private void OnDestroy()
    {
        if (btnContinue != null) btnContinue.onClick.RemoveListener(OnContinue);
    }

    // === Selección ===

    public void SelectAvatar(AvatarCard card)
    {
        // Des-selecciona ambos y elige uno
        if (avatarBoy != null) avatarBoy.SetSelected(false);
        if (avatarGirl != null) avatarGirl.SetSelected(false);

        _selectedAvatar = card;
        if (_selectedAvatar != null) _selectedAvatar.SetSelected(true);

        UpdateContinueButton();
    }

    public void SelectGrade(GradeButton gb)
    {
        // Des-selecciona todos y elige uno
        if (grade1 != null) grade1.SetSelected(false);
        if (grade2 != null) grade2.SetSelected(false);
        if (grade3 != null) grade3.SetSelected(false);

        _selectedGrade = gb;
        if (_selectedGrade != null) _selectedGrade.SetSelected(true);

        UpdateContinueButton();
    }

    private void DeselectAll()
    {
        if (avatarBoy != null) avatarBoy.SetSelected(false);
        if (avatarGirl != null) avatarGirl.SetSelected(false);

        if (grade1 != null) grade1.SetSelected(false);
        if (grade2 != null) grade2.SetSelected(false);
        if (grade3 != null) grade3.SetSelected(false);

        _selectedAvatar = null;
        _selectedGrade = null;
    }

    private void UpdateContinueButton()
    {
        bool ready = (_selectedAvatar != null) && (_selectedGrade != null);
        if (btnContinue != null)
        {
            btnContinue.interactable = ready;
            var cg = btnContinue.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = ready ? 1f : 0.5f;
        }
    }

    // === Persistencia ===

    private void SavePrefs()
    {
        if (_selectedAvatar != null)
            PlayerPrefs.SetString(KEY_SELECTED_AVATAR, _selectedAvatar.avatarId);

        if (_selectedGrade != null)
            PlayerPrefs.SetInt(KEY_SELECTED_GRADE, _selectedGrade.grade);

        PlayerPrefs.Save();
    }

    private void TryRestoreFromPrefs()
    {
        string savedAvatar = PlayerPrefs.GetString(KEY_SELECTED_AVATAR, "");
        int savedGrade = PlayerPrefs.GetInt(KEY_SELECTED_GRADE, 0);

        // Avatar
        if (!string.IsNullOrEmpty(savedAvatar))
        {
            if (savedAvatar == "boy" && avatarBoy != null)
                SelectAvatar(avatarBoy);
            else if (savedAvatar == "girl" && avatarGirl != null)
                SelectAvatar(avatarGirl);
        }

        // Grado
        if (savedGrade == 1 && grade1 != null) SelectGrade(grade1);
        else if (savedGrade == 2 && grade2 != null) SelectGrade(grade2);
        else if (savedGrade == 3 && grade3 != null) SelectGrade(grade3);
    }

    // === Continuar ===

    private void OnContinue()
    {
        if (_selectedAvatar == null || _selectedGrade == null) return;

        var uid = PlayerPrefs.GetString("uid", "");
        if (string.IsNullOrEmpty(uid))
        {
            Debug.LogWarning("[SelectionController] UID vacío. ¿Hiciste login?");
            return;
        }

        // Asegura baseUrl del backend si lo tienes en otro script
        // ProfileClient.BaseUrl = ...; // opcional: setear aquí si no lo haces en Awake

        var dto = new ProfileDTO
        {
            user_id = uid,
            avatar = _selectedAvatar.avatarId,  // "boy" | "girl"
            grade = _selectedGrade.grade        // 1|2|3
        };

        // Deshabilita botón mientras guarda (opcional)
        if (btnContinue) btnContinue.interactable = false;

        StartCoroutine(ProfileClient.PutProfile(dto,
            onOk: (res) =>
            {
                // guarda cache local para arranque rápido
                PlayerPrefs.SetString(SelectionController.KEY_SELECTED_AVATAR, res.avatar);
                PlayerPrefs.SetInt(SelectionController.KEY_SELECTED_GRADE, res.grade);
                PlayerPrefs.Save();

                // Navega (GoToSceneId si existe, si no LoadScene)
                GoToSceneId goTo = btnContinue.GetComponent<GoToSceneId>();
                if (goTo != null) goTo.Go();
                else SceneManager.LoadScene(nextSceneName);
            },
            onErr: (err) =>
            {
                Debug.LogError("[Profile] PUT error: " + err);
                if (btnContinue) btnContinue.interactable = true; // reintentar
            }
        ));
    }


}
