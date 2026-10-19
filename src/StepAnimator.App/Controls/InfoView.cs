using StepAnimator.App.Rendering;
using StepAnimator.Core.Model;

namespace StepAnimator.App.Controls;

/// <summary>手順の「確認すること」「つまずきやすい点」「参考にした実物」を縦に並べる。</summary>
public sealed class InfoView : FlowLayoutPanel
{
    private readonly Font _head = new(StageRenderer.UiFamily, 10f, FontStyle.Bold);
    private readonly Font _body = new(StageRenderer.UiFamily, 9.5f);

    public InfoView()
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        BackColor = Color.White;
        Padding = new Padding(10, 6, 6, 6);
    }

    public void SetStep(Step step)
    {
        SuspendLayout();
        foreach (Control c in Controls) c.Dispose();
        Controls.Clear();
        Section("✔ 確認すること", Palette.Done, step.Checks);
        Section("⚠ つまずきやすい点", Palette.Orange, step.Pitfalls);
        Section("📁 参考にした実物", Palette.SubText, step.References);
        ResumeLayout();
        Relayout();
        AutoScrollPosition = new Point(0, 0);
    }

    private void Section(string title, Color color, IReadOnlyList<string> lines)
    {
        if (lines.Count == 0) return;
        Controls.Add(new Label { Text = title, Font = _head, ForeColor = color, AutoSize = true, Margin = new Padding(0, 6, 0, 2) });
        foreach (var l in lines)
        {
            Controls.Add(new Label { Text = "・" + l, Font = _body, ForeColor = Palette.Ink, AutoSize = true, Margin = new Padding(6, 1, 0, 1) });
        }
    }

    private void Relayout()
    {
        var w = Math.Max(120, ClientSize.Width - Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 8);
        foreach (Control c in Controls) c.MaximumSize = new Size(w, 0);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Relayout();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _head.Dispose();
            _body.Dispose();
        }
        base.Dispose(disposing);
    }
}
