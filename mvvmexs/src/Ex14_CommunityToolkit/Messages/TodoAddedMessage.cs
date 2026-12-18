namespace Ex14_CommunityToolkit.Messages;

/// <summary>Sent by NewTodoViewModel, received by TodoListViewModel.</summary>
public record TodoAddedMessage(string Title, int Priority);
