using UnityEngine;

public class ImGuiDropDown
{
    public string mainButtonName;
    public List<string> buttons = new List<string>();

    private bool isOpen = false;
    private int selectedIndex = -1;

    public ImGuiDropDown(string mainButtonName, List<string> buttons)
    {
        this.mainButtonName = mainButtonName;
        this.buttons = buttons;
    }

    public int Draw()
    {
        int result = selectedIndex;

        GUILayout.BeginVertical(GUILayout.Width(200));

        // Main button
        string label = selectedIndex >= 0 ? buttons[selectedIndex] : mainButtonName;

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