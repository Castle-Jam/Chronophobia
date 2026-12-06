namespace SceneManagment
{
    // Scene names in one place, so a typo becomes a compile error.
    // Each name must match the .unity file name and the scene must be in the Build Profile scene list.
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string Level01 = "Level01";
        public const string Level02 = "Level02";
        public const string Level03 = "Level03";
        public const string EndScreen = "EndScreen";
        public const string Credits = "Credits";
    }
}
