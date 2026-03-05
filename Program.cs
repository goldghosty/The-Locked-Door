// See https://aka.ms/new-console-template for more information

int startingPasscode = GetPass("What is the initial passcode?: ");

Door door1 = new Door(startingPasscode);

while (true)
{
    Console.WriteLine($"The door is currently {door1.State}. Choose what you'd like to do next: open, close, lock, unlock, change passcode: ");
    string input = Console.ReadLine();
   switch (input)
    {
        case "open":
            door1.Open();
            break;
        case "close":
            door1.Close();
            break;
        case "lock":
            door1.Lock();
            break;
        case "unlock":
            int guess = GetPass("What is the initial passcode?: ");
            door1.Unlock(guess);
                break;
        case "change passcode":
            int currentCode = GetPass("What is the current passcode?: ");
            int newCode = GetPass("Please enter the new initial code: ");
            door1.ChangePass(currentCode, newCode);
            break;

    }
}

int GetPass(string text)
{

    Console.Write(text);
    return Convert.ToInt32(Console.ReadLine());
   
}


public class Door
{
    public DoorState State { get; set; }
    private int _passcode;



    public Door(int startingPasscode)
    {
        _passcode = startingPasscode;
        State = DoorState.Locked;
    }

    public void Close()
    {
        if (State == DoorState.Open) State = DoorState.Closed;
    }

    public void Open()
    {
        if (State == DoorState.Closed) State = DoorState.Open;
    }

    public void Lock()
    {
        if (State == DoorState.Closed) State = DoorState.Locked;
    }

    public void Unlock(int passcode)
    {
        if (State == DoorState.Locked && passcode == _passcode) State = DoorState.Closed;
    }

    public void ChangePass(int oldPass, int newPass)
    {
        if (oldPass == _passcode) _passcode = newPass;
    }
}

public enum DoorState { Open, Closed, Locked }
