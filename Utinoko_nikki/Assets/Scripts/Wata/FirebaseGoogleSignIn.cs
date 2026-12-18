using UnityEngine;
using System.Threading.Tasks;

public class FirebaseGoogleSignIn : MonoBehaviour
{
    private bool isProcessing = false;

    private void OnEnable()
    {
        GoogleSignInManager.OnSignInSuccess += HandleGoogleSignInSuccess;
        GoogleSignInManager.OnSignInError += HandleGoogleSignInError;
    }

    private void OnDisable()
    {
        GoogleSignInManager.OnSignInSuccess -= HandleGoogleSignInSuccess;
        GoogleSignInManager.OnSignInError -= HandleGoogleSignInError;
    }

    private async void HandleGoogleSignInSuccess(string idToken)
    {
        if (isProcessing)
            return;

        isProcessing = true;

        try
        {
            if (FirebaseManager.Instance == null ||
                FirebaseManager.Instance.Auth == null)
            {
                Debug.LogError("Firebaseが初期化されていません");
                return;
            }

            bool success = await FirebaseManager.Instance.LoginWithGoogle(idToken);

            if (success)
            {
                Debug.Log("Firebase Googleログイン成功！");
            }
            else
            {
                Debug.LogError("Firebase Googleログイン失敗");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Googleログイン処理エラー: {e}");
        }
        finally
        {
            isProcessing = false;
        }
    }

    private void HandleGoogleSignInError(string error)
    {
        Debug.LogError($"Google認証エラー: {error}");
    }
}
