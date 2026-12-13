namespace DreamsOfBlood.Interaction
{
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        bool CanInteract(UnityEngine.GameObject interactor);
        void Interact(UnityEngine.GameObject interactor);
    }
}
