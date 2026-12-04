namespace HemaAI
{
    // Drives which cards the training HUD shows, keyed off the same HEMA Rating slider
    // that already sets enemy difficulty in HemaAIMod/HemaRatingMapper.
    public enum HemaMoveTier
    {
        Beginner,      // guards and basic single cuts/thrusts
        Intermediate,  // named single techniques, plus feints and small (2-phase) combos
        Advanced,      // multi-phase (3+ step) combos
    }

    public struct HemaMoveData
    {
        public string name;
        public string originalTerm;
        public string description;

        // Reuses PlayerStateTracker's 5-zone attack classification so a future
        // pose-check can compare the player's actual swing against this target.
        public PlayerStateTracker.AttackZone targetZone;

        public HemaMoveTier tier;

        // Path relative to <mod folder>/Images/, e.g. "Longsword/oberhau.png".
        // Null/empty means no manuscript thumbnail is available for this move.
        public string imageFile;

        public HemaMoveData(string name, string originalTerm, string description, PlayerStateTracker.AttackZone targetZone, HemaMoveTier tier, string imageFile = null)
        {
            this.name = name;
            this.originalTerm = originalTerm;
            this.description = description;
            this.targetZone = targetZone;
            this.tier = tier;
            this.imageFile = imageFile;
        }
    }
}
