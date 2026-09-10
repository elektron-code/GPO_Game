public enum QuestStatus
{
    Active,
    NotAccepted,    //  вест доступен, но еще не прин€т игроком
    InProgress,     // »грок прин€л квест, выполн€етс€
    Completed,      // ”слови€ квеста выполнены, но не сдано NPC
    TurnedIn        //  вест полностью завершен, награды получены
}