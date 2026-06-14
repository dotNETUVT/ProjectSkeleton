using System.Collections.Generic;
using System.Linq;

namespace TheAdventure;

public sealed record GuessResult(string Guess, IReadOnlyList<LetterFeedback> Feedback)
{
    public bool IsCorrect => Feedback.All(feedback => feedback == LetterFeedback.Correct);
}