namespace Market.Domain.Entities.Tutoring;

/// <summary>How a student prefers lessons. Replaces the old free text "Online" / "InClass" / "Inclass".</summary>
public enum PreferredLessonMode
{
    Online = 0,
    InPerson = 1
}
