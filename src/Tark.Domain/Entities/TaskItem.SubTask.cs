namespace Tark.Domain.Entities;

public sealed partial class TaskItem
{
    // A SubTask has no lifecycle outside its owning TaskItem.
    public sealed class SubTask
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();

        public string Name { get; private set; }

        public bool IsCompleted { get; private set; }

        private SubTask()
        {
            Name = string.Empty;
        }

        internal SubTask(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name.Trim();
        }

        public void Complete()
        {
            IsCompleted = true;
        }

        public void Reopen()
        {
            IsCompleted = false;
        }
    }
}
