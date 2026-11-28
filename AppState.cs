namespace Summit;

public class AppState
{
    public List<Target> targets = new List<Target>();
    public bool IsDirty = true;
    public ScreenLayoutType ScreenLayoutType;
    public int SelectedTargetIndex = 0;
    public IMode CurrentMode = new TargetsMod() ;



    public string? Message {get;private set;}
    public DateTime MessageUtil {get;private set;}
    public bool MessageError {get;private set;}

    public void SetMessage(string message,bool error,int second = 3)
    {
        Message = message;
        MessageUtil = DateTime.Now.AddSeconds(second);
        MessageError = error;
    }

}
