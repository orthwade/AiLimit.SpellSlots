using UnityEngine;

public class ImGuiDropDown
{
    public List<string> buttons = new List<string>();

    private bool isOpen = false;
    public int selectedIndex = -1;

    public ImGuiDropDown(List<string> buttons, int index = -1)
    {
        this.buttons = buttons;
        this.selectedIndex = index;
    }

    public int Draw()
    {
        int result = selectedIndex;

        GUILayout.BeginVertical(GUILayout.Width(200));

        // Main button
        string label = selectedIndex >= 0 ? buttons[selectedIndex] : buttons[0];

        if (GUILayout.Button(label, GUILayout.Height(25)))
        {
            isOpen = !isOpen;
        }

        // Dropdown list
        if (isOpen)
        {
            GUILayout.BeginVertical("box");

            for (int i = 0; i < buttons.Count; i++)
            {
                if (GUILayout.Button(buttons[i]))
                {
                    selectedIndex = i;
                    isOpen = false;
                }
            }

            GUILayout.EndVertical();
        }

        GUILayout.EndVertical();

        if(selectedIndex != result)
            result = selectedIndex;
        else
            result = -1;

        return result;
    }

    public string GetSelected()
    {
        if (selectedIndex < 0)
            return null;

        return buttons[selectedIndex];
    }
}