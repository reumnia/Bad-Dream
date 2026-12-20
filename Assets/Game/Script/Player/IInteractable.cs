public interface IInteractable
{
    float InteractRange { get; }   // jarak interaksi milik objek ini
    bool CanInteract();
    void Interact();
}