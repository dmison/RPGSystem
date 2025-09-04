using UnityEngine;

public class ExpGameController : MonoBehaviour
{
    private string _hcYaml = "- variables:\n    - name: \\\"allowed_in_workshop\\\"\n      type: \\\"boolean\\\"\n      value: \\\"true\\\"\n    - name: \\\"noticed_progress\\\"\n      type: \\\"int\\\"\n      value: \\\"0\\\"\n    - name: \\\"found_clues\\\"\n      type: \\\"int\\\"\n      value: \\\"0\\\"\n    - name: \\\"got_materials\\\"\n      type: \\\"int\\\"\n      value: \\\"0\\\"\n\n- locations:\n    - id: \\\"WORKSHOP\\\"\n      name: \\\"Workshop\\\"\n      active: \\\"allowed_in_workshop == true\\\"\n      text: \\\"This is the workshop\\\"\n      clocks:\n        - id: \\\"NOTICED\\\"\n          active: \\\"allowed_in_workshop\\\"\n          segments: 8\n          name: \\\"Noticed.\\\"\n          cycle: 0\n          progress: \\\"noticed_progress\\\"\n          results:\n            - set: \\\"allowed_in_workshop\\\"\n              value: \\\"false\\\"\n        - id: \\\"CLUES\\\"\n          active: \\\"found_clues < 5\\\"\n          segments: 8\n          name: \\\"Found clues.\\\"\n          cycle: 0\n          progress: \\\"found_clues\\\"\n          results:\n            - set: \\\"allowed_in_workshop\\\"\n              value: \\\"false\\\"\n      actions:\n        - id: \\\"SEARCHING\\\"\n          name: \\\"Search for clues\\\"\n          active: \\\"allowed_in_workshop\\\"\n          requirements:\n            - name: \\\"skill_investigate\\\"\n              type: \\\"boolean\\\"\n              value: \\\"true\\\"\n          results:\n            - success:\n                - set: \\\"found_secret\\\"\n                  value: \\\"found_secret+2\\\"\n            - mixed:\n                - set: \\\"found_secret\\\"\n                  value: \\\"found_secret+1\\\" \n                - set: \\\"noticed_progress\\\"\n                  value: \\\"noticed_progress+1\\\"\n            - fail:\n                - set: \\\"noticed_progress\\\"\n                  value: \\\"noticed_progress+2\\\"\n                  \n        - id: \\\"RECYCLE\\\"\n          name: \\\"Recycle Trash\\\"\n          active: \\\"true\\\"\n          requirements:\n            - name: \\\"trash\\\"\n              type: \\\"int\\\"\n              value: \\\"5\\\"\n          results:\n            - success:\n                - set: \\\"got_materials\\\"\n                  value: \\\"got_materials+2\\\"\n";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
