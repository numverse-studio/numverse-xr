using UnityEngine;

public class LoginUI : MonoBehaviour
{
    public async void OnClickLogin()
    {
        // TODO: llamar AuthService.Login() si luego lo implementas
        await SceneFlow.I.SwapContent("SCN_Capture");
    }
}
