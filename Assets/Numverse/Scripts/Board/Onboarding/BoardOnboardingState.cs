public enum BoardOnboardingState
{
    None,

    // El niño acaba de entrar a SCN_Board
    Arrival,

    // Se guía la atención al panel izquierdo con la foto capturada
    FocusCapturedExercise,

    // Se guía la atención a la pizarra principal
    FocusBoard,

    // El niño debe presionar "Comenzar"
    ReadyToSolve,

    // El niño ya puede resolver/dibujar
    Solving,

    // El niño presionó "Terminé" y debe elegir alternativa
    ChooseAnswer,

    // El niño respondió correctamente
    FeedbackCorrect,

    // El niño respondió mal, pero puede intentar nuevamente
    FeedbackWrong,

    // Se muestra la explicación paso a paso
    Explanation,

    FocusAssistantPanel,
}