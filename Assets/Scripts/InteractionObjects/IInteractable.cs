using UnityEngine;

public interface IInteractable
{
    bool CanInteract(GameObject interactor); // Можно ли взаимодействовать?
    void Interact(GameObject interactor);    // Выполнить взаимодействие
}