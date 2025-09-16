namespace RPGMechanics.Inputs
{
    public class RpgAction
    {
        public string Id;
        public string Name;
        
        // - id: "SEARCHING"
        // name: "Search for clues"
        // active: "allowed_in_workshop"
        // requirements:
        // - name: "skill_investigate"
        // type: "boolean"
        // value: "true"
        // results:
        // - success:
        // - set: 'found_secret'
        // value: 'found_secret+2'
        //     - mixed:
        // - set: 'found_secret'
        // value: 'found_secret+1' 
        //     - set: 'noticed_progress'
        // value: 'noticed_progress+1'
        //     - fail:
        // - set: 'noticed_progress'
        // value: 'noticed_progress+2'
        //               
        //     - id: "RECYCLE"
        // name: "Recycle Trash"
        // active: "true"
        // requirements:
        // - name: "trash"
        // type: "int"
        // value: "5"
        // results:
        // - success:
        // - set: 'got_materials'
        // value: 'got_materials+2'

    }
}