using System;

namespace NutriQuest;

public class MissingAssetException : Exception
{
    public MissingAssetException(string message) : base(message) { }
}