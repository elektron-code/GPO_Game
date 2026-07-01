public interface ILoadingScreen
{
    void SetProgress(float normalizedProgress); // 0..1
    void SetText(string message);
    void Show();
    void Hide();
}