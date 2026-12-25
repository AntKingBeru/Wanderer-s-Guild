// One build-mode tool (State pattern — BuildToolController holds the current one and feeds it the pointer each frame).
namespace WanderersGuild
{
    public interface IBuildTool
    {
        BuildToolKind Kind { get; }

        void Enter();

        // Hides everything the tool shows.
        void Exit();

        void Tick(in BuildToolInput input);

        // Esc: true when the tool used it (a drag canceled); false lets the controller back out of the tool.
        bool Cancel();
    }
}