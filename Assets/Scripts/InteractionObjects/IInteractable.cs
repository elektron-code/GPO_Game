public interface IInteractable
{
    bool CanInteract(); // Можно ли взаимодействовать?
    void Interact();    // Выполнить взаимодействие
    void StopInteract();
}