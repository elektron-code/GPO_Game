using UnityEngine;

public class EatAction : IItemAction
{
    private readonly Food _food;
    private float _lastEatTime;

    private const string _eatSoundName = "EatSound";

    public float Cooldown => 1f; // Можно вынести в параметры еды позже

    public EatAction(Food food)
    {
        _food = food;
    }

    public bool CanPerform(GameObject user)
    {
        PlayerHunger hunger = user.GetComponent<PlayerHunger>();
        if (hunger == null) return false;

        // Нельзя есть, если сытость уже максимальна
        return hunger.CurrentHunger < hunger.MaxHunger;
    }

    public void Perform(GameObject user, ISFXPlayer sfxPlayer = null)
    {
        PlayerHunger hunger = user.GetComponent<PlayerHunger>();
        if (hunger != null)
        {
            hunger.Eat(_food.GetHungerRestore);
            Debug.Log($"{_food.Name} съедено, восстановлено {_food.GetHungerRestore} сытости.");
        }
        else
        {
            Debug.LogError("PlayerHunger component not found on user!");
        }
        // Воспроизводим звук 
        if (sfxPlayer != null)
        {
            sfxPlayer.PlaySFX(_eatSoundName, user.transform.position);
        }
        // Здесь не удаляем предмет из инвентаря – это сделает вызывающий код
        // после успешного выполнения, если предмет расходуется.
    }
}