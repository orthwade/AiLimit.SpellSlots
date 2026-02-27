using System.Collections.Generic;
using UnityEngine;

public class ImGuiDropDown
{
    public List<string> Buttons = new List<string>();

    public int SelectedIndex { get; private set; } = -1;

    private bool isOpen;

    public ImGuiDropDown(List<string> buttons, int index = -1)
    {
        Buttons = buttons ?? new List<string>();
        SelectedIndex = Mathf.Clamp(index, -1, Buttons.Count - 1);
    }

    /// <summary>
    /// Draws the dropdown.
    /// Returns the newly selected index, or -1 if nothing changed.
    /// </summary>
    public int Draw(float width = 200f, float buttonHeight = 25f)
    {
        int previousIndex = SelectedIndex;

        GUILayout.BeginVertical(GUILayout.Width(width));

        // Main dropdown button
        string label = (SelectedIndex >= 0 && SelectedIndex < Buttons.Count)
            ? Buttons[SelectedIndex]
            : (Buttons.Count > 0 ? Buttons[0] : "Empty");

        if (GUILayout.Button(label, GUILayout.Height(buttonHeight)))
        {
            isOpen = !isOpen;
        }

        // Dropdown list
        if (isOpen && Buttons.Count > 0)
        {
            GUILayout.BeginVertical("box");

            for (int i = 0; i < Buttons.Count; i++)
            {
                if (GUILayout.Button(Buttons[i]))
                {
                    SelectedIndex = i;
                    isOpen = false;
                }
            }

            GUILayout.EndVertical();
        }

        GUILayout.EndVertical();

        // Return only if changed
        return (SelectedIndex != previousIndex) ? SelectedIndex : -1;
    }

    public string GetSelected()
    {
        if (SelectedIndex < 0 || SelectedIndex >= Buttons.Count)
            return null;

        return Buttons[SelectedIndex];
    }

    public void SetSelected(int index)
    {
        SelectedIndex = Mathf.Clamp(index, -1, Buttons.Count - 1);
    }
}