using System;
namespace ExceptionTask.Exceptions;

public class AgeException : Exception 
{
    public AgeException(): base()
    {
        
    }
    public AgeException(string message): base(message)
    {
        
    }
}