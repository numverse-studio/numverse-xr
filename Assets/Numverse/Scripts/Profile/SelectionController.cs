using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] private TMP_Text txtStatus;
    [Tooltip("Lleva a la siguiente escena. Se llama solo después de guardar, no desde el OnClick")]
    [SerializeField] private GoToSceneId goToNext;

    const string MsgSaveFailed = "¡Ups! No pude guardar. Toca “Continuar” otra vez.";
    const string MsgSession = "Tu sesión terminó. Toca “Continuar” para volver a entrar.";

    // Estado actual
    private AvatarCard _selectedAvatar;
    private GradeButton _selectedGrade;
    private bool _saving;   // hay un guardado en curso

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
        if (_saving) return;

        // Des-selecciona ambos y elige uno
        if (avatarBoy != null) avatarBoy.SetSelected(false);
        if (avatarGirl != null) avatarGirl.SetSelected(false);

        _selectedAvatar = card;
        if (_selectedAvatar != null) _selectedAvatar.SetSelected(true);

        UpdateContinueButton();
    }

    public void SelectGrade(GradeButton gb)
    {
        if (_saving) return;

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
        bool ready = !_saving && (_selectedAvatar != null) && (_selectedGrade != null);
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
        if (_saving || _selectedAvatar == null || _selectedGrade == null) return;

        var uid = PlayerPrefs.GetString("uid", "");
        if (!AuthUIManager.HasSession() || string.IsNullOrEmpty(uid))
        {
            // La sesión no se pudo renovar: hay que volver a ingresar
            SetSaving(true);
            AuthUIManager.ClearSession();
            _ = SceneFlow.I.SwapContent("SCN_Login");
            return;
        }

        var dto = new ProfileDTO
        {
            user_id = uid,
            avatar = _selectedAvatar.avatarId,  // "boy" | "girl"
            grade = _selectedGrade.grade        // 1|2|3
        };

        SetSaving(true);
        SetStatus("Guardando...");

        StartCoroutine(ProfileClient.PutProfile(dto,
            onOk: (res) =>
            {
                // guarda cache local para arranque rápido
                ProfilePrefs.Save(res.avatar, res.grade);

                // Recién con el grado guardado se cambia de escena
                goToNext.Go();
            },
            onErr: (err) =>
            {
                SetSaving(false); // reintentar
                SetStatus(
                    err == ApiError.NoInternet ? AuthUIManager.MsgNoInternet :
                    err == ApiError.SessionEnded ? MsgSession : MsgSaveFailed);
            }
        ));
    }

    private void SetSaving(bool saving)
    {
        _saving = saving;
        UpdateContinueButton();
    }

    private void SetStatus(string msg)
    {
        if (txtStatus) txtStatus.text = msg;
    }
}
