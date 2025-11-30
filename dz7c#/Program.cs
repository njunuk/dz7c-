interface IRemoteControl
{
    public void TurnOn();
    public void TurnOff();
    public void SetChannel(int channel);
}

class TVRemote : IRemoteControl
{
    public void TurnOn()
    {
        Console.WriteLine("TV turned on!");
    }
    public void TurnOff()
    {
        Console.WriteLine("TV turned off!");
    }
    public void SetChannel(int channel)
    {
        Console.WriteLine("Set channel: "+channel);
    }
}

class RadioRemote : IRemoteControl
{
    public void TurnOn()
    {
        Console.WriteLine("Radio turned on!");
    }
    public void TurnOff()
    {
        Console.WriteLine("Radio turned off!");
    }
    public void SetChannel(int channel)
    {
        Console.WriteLine("Now playing channel: " + channel);
    }
}

interface IValidator
{
    public bool Validate(string value);
}

class EmailValidator : IValidator
{
    private string email;
    public EmailValidator(string email)
    {
        this.email = email;
    }
    public bool Validate(string value)
    {
        if (email == value)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

class PasswordValidator : IValidator
{
    private string password;
    public PasswordValidator(string password)
    {
        this.password = password;
    }
    public bool Validate(string value)
    {
        if (value.Length < 8)
        {
            return false;
        }
        if (password == value)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}