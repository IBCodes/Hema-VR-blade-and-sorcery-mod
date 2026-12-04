using System.Collections.Generic;
using static HemaAI.PlayerStateTracker;

namespace HemaAI
{
    // Per-weapon-style drill lists for the training HUD. Keys match the STYLE_ORDER
    // names used in generate_hema_full.py so the same weapon taxonomy is shared
    // between enemy loadouts and player training drills.
    //
    // Tiering: Beginner = guards and basic single cuts/thrusts. Intermediate = the
    // named single techniques a style is actually built from, plus feints and small
    // (2-phase) combos. Advanced = multi-phase (3+ step) combos chaining moves from
    // the tiers below. The combo/feint entries in Intermediate and Advanced are
    // synthesized by chaining already-sourced real named techniques into plausible
    // drilling sequences (standard HEMA pedagogy), not new manuscript claims - flagged
    // per-style below where that's the case.
    public static class HemaMoveCurriculum
    {
        private static readonly Dictionary<string, List<HemaMoveData>> Styles = new Dictionary<string, List<HemaMoveData>>
        {
            // Sourced from the Solothurner Fechtbuch (S.I.554, ~1470s) and Talhoffer's 1467 Fechtbuch
            // (Cod.icon.394a), both Liechtenauer-tradition manuscripts - MS 3227a and Meyer have no
            // Commons-hosted longsword plates. Combos below chain these real named actions together.
            ["Longsword"] = new List<HemaMoveData>
            {
                // Beginner - guards and basic cuts
                new HemaMoveData("Roof Guard", "Vom Tag", "Hold the sword high over your shoulder (or overhead), point up. Stay relaxed - explode into a heavy diagonal cut the moment they commit.", AttackZone.HighRight, HemaMoveTier.Beginner, "Longsword/vom-tag.png"),
                new HemaMoveData("Ox Guard", "Ochs", "Hold the hilt beside your head, point at their face, elbows up. Threatens a thrust to the eyes; drop straight into a cut if they close.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Plow Guard", "Pflug", "Hold the hilt low at your hip, point angled up toward their throat. Flows straight into Unterhau if they cut at your legs.", AttackZone.Thrust, HemaMoveTier.Beginner, "Longsword/pflug.png"),
                new HemaMoveData("Fool's Guard", "Alber", "Let the point hang low toward the ground, looking wide open. Bait their cut, then snap the blade up into their arms and rise into a cut.", AttackZone.LowRight, HemaMoveTier.Beginner, "Longsword/alber.png"),
                new HemaMoveData("Overhead Cut", "Oberhau", "Step forward and cut straight down on a diagonal from Vom Tag, full body weight behind it, aiming for the head or collarbone.", AttackZone.HighRight, HemaMoveTier.Beginner, "Longsword/oberhau.png"),
                new HemaMoveData("Rising Cut", "Unterhau", "From a low guard, drive a diagonal cut upward into their wrists, arms, or ribs as they close in or reload their own cut.", AttackZone.LowRight, HemaMoveTier.Beginner, "Longsword/unterhau.png"),
                new HemaMoveData("Thrust", "Ort", "The instant they hesitate, overextend, or their point drifts off-line at the bind, drive your point into the face or throat.", AttackZone.Thrust, HemaMoveTier.Beginner, "Longsword/ort.png"),
                new HemaMoveData("Near Guard", "Nebenhut", "Hold the sword low beside your rear hip, point trailing back. Hide your reach and rise into a cut the instant they close.", AttackZone.LowLeft, HemaMoveTier.Beginner),
                new HemaMoveData("Change Guard", "Wechsel", "Hold low to your outside line, point trailing toward the ground. Threatens a rising cut to whichever side they open first.", AttackZone.LowRight, HemaMoveTier.Beginner),
                new HemaMoveData("Passing Step", "Zutritt", "Step your rear foot fully past your lead foot in one motion to close distance, landing balanced with your point still on line.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Gathering Step", "Zusatz", "Slide your lead foot forward half a step without passing, gaining ground while your stance and guard stay intact.", AttackZone.Thrust, HemaMoveTier.Beginner),
                // Intermediate - the five Meisterhau and bind techniques
                new HemaMoveData("Wrath Cut", "Zornhau", "When they cut diagonally at your head, step in and meet it with your own diagonal cut on the same line - structure wins the bind.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Longsword/zornhau.png"),
                new HemaMoveData("Crooked Cut", "Krumphau", "Step off-line, cross your wrists, and snap the tip or false edge into their hands or blade - strong against a high guard like Ochs.", AttackZone.LowLeft, HemaMoveTier.Intermediate, "Longsword/krumphau.png"),
                new HemaMoveData("Cross Cut", "Zwerchhau", "Turn your blade flat and cut horizontally into their falling head cut, then whip the flat back to the other temple in the same tempo.", AttackZone.HighLeft, HemaMoveTier.Intermediate, "Longsword/zwerchhau.png"),
                new HemaMoveData("Squinting Cut", "Schielhau", "Throw a false-edge cut on a near-straight line past their guard, and let it collapse into a thrust if they don't yield.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Parting Cut", "Scheitelhau", "Against a low, open guard like Alber, extend your arms and drop a long straight cut down the centerline onto their head or hands.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Winding", "Winden", "At the bind, keep the blades in contact and rotate your hilt through Ochs or Pflug to bring your point onto their face.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Setting Aside", "Absetzen", "As their thrust or cut comes in, angle your point into their blade to deflect it while your own point drives into their chest.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Longsword/absetzen.png"),
                new HemaMoveData("Changing Through", "Durchwechseln", "If they crowd the bind or try to control your blade, drop your point underneath theirs and slip it to the opposite opening.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Chasing After", "Nachreisen", "The instant they pull their blade back to recover, chase in immediately with your own cut or thrust before they reset guard.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Twitching", "Zucken", "If their blade feels soft at the bind, snap your point off and whip it to the opposite opening before they can cover.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Doubling", "Duplieren", "If they out-muscle your cut at a strong close bind, loop your short edge around their blade and strike their other temple.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Mutating", "Mutieren", "If they press hard at the bind, wind your point underneath their blade and sink a thrust into their ribs or armpit instead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Taking Off", "Abnehmen", "When they shove hard against your blade at the bind, release and lift clear, flowing up and over into a cut to the opening they left.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Barrier Guard", "Schrankhut", "Cross your hands and hold the blade low across your front knee, point down. Bars low cuts and threatens a rise to either side.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Long Point Stance", "Langort", "After you strike, punch both arms straight out to full extension, point on their throat, and hold the line.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Longsword/langort.png"),
                new HemaMoveData("The Turner", "Verkehrer", "At the bind, roll your hilt so your thumb turns under the blade, then drive the point down into their face.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Hanging Point", "Hängen", "Let your point sink toward the ground from Ochs or Pflug, blade still covering, ready to lift into a cut or thrust.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Snapping Cut", "Schnappen", "When they clamp hard on the bind, whip your blade free in a short snap and strike the far side of their head.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Setting the Point", "Ansetzen", "The instant their blade goes soft or yields at the bind, drive your point straight in without winding or waiting.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Speaking Window", "Sprechfenster", "Hold the crossed bind a beat and read the pressure - soft means thrust in, hard means wind or cut around them.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                // Intermediate - feints / small combos
                new HemaMoveData("Feint High, Cut Low", null, "Feint Oberhau at their head; when they lift to block, drop the cut into Unterhau at their exposed leg.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Draw and Redirect", null, "Start Zwerchhau toward one temple; the instant they commit to parry, snap your point to the opposite opening.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Snap", null, "Throw Oberhau high to pull their guard up, then snap your blade off the bind (Schnappen) into their opposite temple.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                // Advanced - multi-phase combos
                new HemaMoveData("Bind Escalation", null, "Throw Zornhau into their cut; if they hold the bind, Winden through Ochs for the thrust; if they resist that too, Duplieren around to their other temple.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Provoke and Punish", null, "Bait with Fool's Guard low and open; when they commit to the cut, Absetzen to deflect and thrust, then Nachreisen if they try to reset.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Chase the Recovery", null, "Feint Zwerchhau high to pull their guard; when they parry, Durchwechseln under to the low opening, then finish with a rising Unterhau.", AttackZone.LowRight, HemaMoveTier.Advanced),
                new HemaMoveData("The Overrun", null, "Bait low from Alber; when they cut your legs, press forward and overrun them (Überlaufen) with Oberhau to the head.", AttackZone.HighRight, HemaMoveTier.Advanced),
                new HemaMoveData("Tear and Cross", null, "Meet their cut with Zornhau; if they clamp the bind, tear your blade free (Ausreissen) and rip Zwerchhau into the far temple.", AttackZone.HighLeft, HemaMoveTier.Advanced),
                new HemaMoveData("Turned Deception", null, "Throw Krumphau at their hands; if they resist, turn your hilt (Verkehrer) and set the point (Ansetzen) into their face.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Window and Snap", null, "Bind from Ochs and hold the Speaking Window a beat; the moment they push hard, snap (Schnappen) to the open side of their head.", AttackZone.HighRight, HemaMoveTier.Advanced),
            },
            // Sourced from Alfred Hutton's "Cold Steel: A Practical Treatise on the Sabre" (1889), full
            // parry/cut system verified against the archive.org text. Combos chain these real actions.
            ["Saber"] = new List<HemaMoveData>
            {
                // Beginner - guards and basic cuts
                new HemaMoveData("Guard", "Medium Guard", "Stand bladed, right foot forward, knees soft. Point at eye height, hand between quarte and tierce.", AttackZone.Thrust, HemaMoveTier.Beginner, "Saber/guard.png"),
                new HemaMoveData("St. George's Guard", null, "Raise your hilt above your head, elbow tucked behind it, edge up - your ceiling against a vertical head cut.", AttackZone.HighRight, HemaMoveTier.Beginner, "Saber/st-georges-guard.png"),
                new HemaMoveData("Head Cut (Left)", "Cut I", "Snap a diagonal downward cut across your body from the wrist - land on the opponent's left cheek or temple.", AttackZone.HighLeft, HemaMoveTier.Beginner, "Saber/head-cut-left.png"),
                new HemaMoveData("Head Cut (Right)", "Cut II", "Same snapping wrist-cut, mirrored - land diagonally on the opponent's right cheek or temple.", AttackZone.HighRight, HemaMoveTier.Beginner, "Saber/head-cut-right.png"),
                new HemaMoveData("Advance", "To Advance", "Step forward six inches with your lead foot, then close with the rear foot - gain ground without breaking guard.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Retreat", "To Retire", "Step back six inches with your rear foot, then follow with the lead foot - give ground without dropping your guard.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Hanging Guard", null, "Raise your hilt high, elbow bent, point dropped toward their hip, edge up - shelter here while recovering after an attack.", AttackZone.HighLeft, HemaMoveTier.Beginner),
                // Intermediate - the full parry set, remaining cuts, and core actions
                new HemaMoveData("Prime Parry", "Prime", "Drop the point down, blade near-vertical, hand crossed slightly left - block a horizontal cut at your belly.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Seconde Parry", "Seconde", "Drop the point to your right-front, blade angled down - block a rising cut at your leg or right flank.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Tierce Parry", "Tierce", "Palm down, point up, hilt out right, edge front-right - catch the downward cut at your right cheek on your forte.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Saber/tierce-parry.png"),
                new HemaMoveData("Quarte Parry", "Quarte", "Palm up, cross the hilt left, point up - catch the downward cut aimed at your left cheek close to the guard.", AttackZone.HighLeft, HemaMoveTier.Intermediate, "Saber/quarte-parry.png"),
                new HemaMoveData("Sixte Parry", "Sixte", "Raise the point slightly and take the cut on the back of your blade - a lighter outside catch for a right-cheek cut.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Septime Parry", "Septime", "Turn edge left and drop the point low on the inside line - catch a rising cut at your front knee.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Octave Parry", "Octave", "Drop the point low and out right, catch the cut on the back of your blade - guards your outside knee or low flank.", AttackZone.LowRight, HemaMoveTier.Intermediate, "Saber/octave-parry.png"),
                new HemaMoveData("Knee Cut (Inside)", "Cut III", "From a low guard, whip the edge up diagonally into the inside of the opponent's leading knee.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Knee Cut (Outside)", "Cut IV", "Same rising cut, opposite angle - whip up into the outside of the opponent's leading knee.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Belly Cut", "Cut V", "Sweep the blade flat and horizontal into the opponent's left side or belly - a wrist cut, not a swing.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Flank Cut", "Cut VI", "Mirror the belly cut - sweep horizontally into the opponent's right side, just below the ribs.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Head Cut (Vertical)", "Cut VII", "Chop straight down the centerline onto the crown - a rare, fully committed cut, only when they're flat-footed.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Lunge", "The Lounge", "Extend your point first, then drive the front foot forward and snap the back leg straight in one burst.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Saber/lunge.png"),
                new HemaMoveData("Time Cut", null, "As their cut arrives, snatch the target back out of range and land your own cut in the same beat.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Saber/time-cut.png"),
                new HemaMoveData("Riposte", "The Return", "The instant your parry lands, fire your cut or thrust straight back from the bind before they recover.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Cut-Over (Coupé)", "Coupé", "Lift your point just clear of their blade and drop it down the other side - switch lines without losing contact or time.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Beat Attack", "The Beat", "Strike the back of your blade sharply against theirs to knock it off-line, then attack the opening in the same beat.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Moulinet", "Moulinet", "Whip the blade in a full circle from the wrist alone, shoulder still, point tracing the loop - the engine behind every cut.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Saber/moulinet.png"),
                new HemaMoveData("Circular Parry", null, "Sweep your blade in a full circle from rear to front, back-edge leading, to spiral a thrust off-line before it lands.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Saber/circular-parry.png"),
                new HemaMoveData("Passata Sotto", "Passata Sotto", "Slide your rear foot back and drop low, off hand on the ground, hilt held high - thrust up as their cut passes overhead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                // Intermediate - feints / small combos
                new HemaMoveData("Feint High, Cut Low", null, "Feint Head Cut Right at their cheek; when they move to Tierce, drop into Flank Cut below.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Draw the Parry", null, "Threaten Head Cut Left; if they commit to Quarte, disengage the wrist and land Belly Cut instead.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Draw and Cut-Over", null, "Feint Head Cut Right to draw Tierce, then cut over their blade and land Head Cut Left before they recover.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Beat and Cut", null, "Beat their blade aside with a sharp strike, then sweep your Belly Cut into the opening before they re-guard.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Advance to the Lunge", null, "Close distance with a short advance, then explode into the lunge the instant they are in range - don't lunge from too far.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                // Advanced - multi-phase combos
                new HemaMoveData("Compound Attack", "Attaque Composée", "Feint Head Cut Left, disengage under their Quarte parry, then finish with the Lunge to the chest.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Beat, Draw, Finish", null, "Beat their blade to draw a reaction, feint Head Cut Right, then land Flank Cut as they commit to the wrong parry.", AttackZone.LowRight, HemaMoveTier.Advanced),
                new HemaMoveData("Time and Riposte", null, "Time Cut into their advance; if they still land a parry, fire the Riposte immediately before they reset.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Advance, Beat, Cut", null, "Advance to close measure, beat their blade off-line, then fire Head Cut Right into the opening - three beats, one breath.", AttackZone.HighRight, HemaMoveTier.Advanced),
                new HemaMoveData("Feint, Cut-Over, Lunge", null, "Feint Head Cut Left, cut over their answering Quarte, then lunge the thrust home on the newly-opened line.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Retreat Under Hanging Guard, Time Cut", null, "Retire a step under Hanging Guard to bait their lunge, then time-cut their overextended arm as it arrives.", AttackZone.HighRight, HemaMoveTier.Advanced),
                new HemaMoveData("Circular Parry, Riposte to the Flank", null, "Spiral their thrust off-line with the circular parry, then riposte at once into their exposed flank without resetting.", AttackZone.LowRight, HemaMoveTier.Advanced),
            },
            // Sourced from Salvator Fabris's "De lo Schermo overo Scienza d'Arme" (1606) and Ridolfo
            // Capo Ferro's "Gran Simulacro dell'Arte e dell'Uso della Scherma" (1610) - both PD scans on
            // Wikimedia Commons. Thrust-heavy is accurate to the source, not a lack of variety.
            ["Rapier"] = new List<HemaMoveData>
            {
                new HemaMoveData("Lunge", "Affondo", "Drive off the back leg into a full-length extension, throwing the point out to close distance before the opponent can react.", AttackZone.Thrust, HemaMoveTier.Beginner, "Rapier/lunge.png"),
                new HemaMoveData("Quarta Thrust", "Quarta", "A straight thrust with the hand turned palm-up, taking the inside line while the hilt shields the sword hand.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Rapier/quarta-thrust.png"),
                new HemaMoveData("Counter-Time Void", "Contra-tempo", "As the opponent lunges, twist clear of the line and thrust in the same instant, turning their own tempo against them.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Rapier/counter-time-void.png"),
                new HemaMoveData("Sword Gain", "Guadagnare la Spada", "Walk the blade sideways onto the opponent's, closing the line and controlling their steel before pressing the point home.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Rapier/sword-gain.png"),
                new HemaMoveData("Passing Seizure Thrust", "Passata con Presa di Spada", "Pass forward with the off hand seizing the opponent's blade or wrist while the point drives home.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Rapier/passing-seizure-thrust.png"),
                new HemaMoveData("Feint and Disengage", "Cavazione", "Feint a thrust to the outside line; when they move to parry, disengage under to the inside line and thrust home.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Advance", "Passo Avanti", "Step the front foot forward first, then drag the back foot up to match - close distance without overcommitting.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Retreat", "Passo Indietro", "Step the back foot away first, then draw the front foot back to guard - create distance without turning your back.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Feint and Beat", null, "Feint a high thrust; when they lift to parry, beat their blade down and drive the real thrust through the opened low line.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Gain, Feint, Finish", null, "Gain their blade to close the line, feint a high thrust to draw the parry, then land Counter-Time Void as they commit.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Void, Gain, Finish", null, "Void their lunge with Counter-Time, gain their blade as they recover, then finish with the Passing Seizure Thrust.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Double Disengage", null, "Disengage once to draw the parry, disengage again as they chase it, then land the Quarta Thrust down the line they vacated.", AttackZone.Thrust, HemaMoveTier.Advanced),
            },
            ["Rapier_Dagger"] = new List<HemaMoveData>
            {
                new HemaMoveData("High Dagger Parry", "Parata Alta di Daga", "The dagger sweeps up and across to catch a high incoming thrust, clearing the line so the rapier can answer.", AttackZone.HighLeft, HemaMoveTier.Beginner, "Rapier_Dagger/high-dagger-parry.png"),
                new HemaMoveData("Advance with Cover", null, "Step forward behind your dagger hand held high, sword trailing ready to thrust the instant they react.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Disarm", "Disarmo", "The dagger hand traps and levers the opponent's sword hilt, twisting the blade free while the rapier point stays on target.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Rapier_Dagger/disarm.png"),
                new HemaMoveData("Strike Over the Dagger", "Ferire Sopra la Daga", "The sword arcs up and over the opponent's dagger guard to land on the open high line.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Rapier_Dagger/strike-over-dagger.png"),
                new HemaMoveData("Sword-Dagger Bind", "Legare di Spada e Pugnale", "Sword and dagger close together to trap and pin the opponent's blade before the point drives home.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Rapier_Dagger/sword-dagger-bind.png"),
                new HemaMoveData("Triple Dagger Parry", null, "The dagger beats back a fast combination of three attacks in a row, resetting the guard after each one.", AttackZone.HighLeft, HemaMoveTier.Intermediate, "Rapier_Dagger/triple-dagger-parry.png"),
                new HemaMoveData("Feint and Bind", null, "Feint a thrust to the outside; when they move the dagger to parry, bind their blade and drive the point home on the inside line.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Strike Over", null, "Feint low to draw the dagger down, then Strike Over the Dagger into the high line they just opened.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Parry, Trap, Disarm", null, "Take their thrust on High Dagger Parry, trap their sword arm with your dagger hand, then twist into the Disarm as they try to withdraw.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Triple Parry into Disarm", null, "Beat back their combination with the Triple Dagger Parry, then seize their sword hilt and finish with the Disarm.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Bind, Feint, Finish", null, "Close into the Sword-Dagger Bind, feint disengaging low, then drive the true thrust high as they chase the feint.", AttackZone.Thrust, HemaMoveTier.Advanced),
            },
            // Sourced from Domenico Angelo's "L'École des Armes" (1763) - James Gwyn's original
            // instructional drawings, held by the Yale Center for British Art, released CC0 on Commons.
            ["Smallsword"] = new List<HemaMoveData>
            {
                new HemaMoveData("Thrust of Tierce", "Coup de Tierce", "Lunge with the hand held in tierce (nails down), driving the point straight along the outside line.", AttackZone.Thrust, HemaMoveTier.Beginner, "Smallsword/tierce-thrust.png"),
                new HemaMoveData("Thrust of Quarte", "Coup de Quarte", "From the quarte guard, extend and lunge, sending the point down the inside line with the nails turned up.", AttackZone.Thrust, HemaMoveTier.Beginner, "Smallsword/quarte-thrust.png"),
                new HemaMoveData("Parry of Tierce", "Parade de Tierce", "Sweep the blade out to the high outside line to block the incoming tierce thrust before it lands.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Smallsword/parry-of-tierce.png"),
                new HemaMoveData("Flanconnade", "Coup de Flanconnade", "While holding the opponent's blade in quarte, disengage under and thrust into their exposed flank.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Smallsword/flanconnade.png"),
                new HemaMoveData("Disarm", "Desarmement", "After parrying the quarte thrust, twist the blade against the opponent's hilt to wrench the sword from their grip.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Smallsword/disarm.png"),
                new HemaMoveData("Passing Thrust in Quarte", "Passe en Quarte", "Instead of lunging, step the back foot fully past the front, closing the whole distance to drive the point home.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Smallsword/passing-thrust.png"),
                new HemaMoveData("Guard", null, "Stand bladed, sword arm relaxed, point level with the eye, back hand raised for balance - the ready position for every action.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Feint and Disengage", null, "Feint the Thrust of Quarte; when they move to parry, disengage under and land on the outside line instead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Flanconnade", null, "Feint the Thrust of Tierce high; when they parry, wind under into the Flanconnade at their exposed flank.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Double Feint", null, "Feint tierce, feint quarte in the same breath, then land the Passing Thrust as they scramble to cover both.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Parry, Bind, Disarm", null, "Parry of Tierce to stop their attack, bind their blade tight, then finish with the Disarm as they try to pull free.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Parry, Feint, Disarm", null, "Parry of Tierce to stop the attack, feint a return thrust to freeze them, then finish with the Disarm.", AttackZone.Thrust, HemaMoveTier.Advanced),
            },
            // Sourced from Royal Armouries MS I.33 ("Tower Fechtbuch", c. 1300) - the oldest surviving illustrated fencing manual.
            ["ArmingSword_Buckler"] = new List<HemaMoveData>
            {
                new HemaMoveData("First Ward", "Prima Custodia", "Sword held crossed low under the buckler arm, coiled to spring into a rising cut.", AttackZone.LowRight, HemaMoveTier.Beginner, "ArmingSword_Buckler/first-ward.png"),
                new HemaMoveData("Long Point", "Langort", "The sword arm drives straight out toward the face, threatening a thrust and holding the opponent at range.", AttackZone.Thrust, HemaMoveTier.Beginner, "ArmingSword_Buckler/long-point.png"),
                new HemaMoveData("Krucke (the Crutch)", "Krucke", "A crossed rising parry that hooks and braces aside an incoming low cut or thrust.", AttackZone.LowLeft, HemaMoveTier.Intermediate, "ArmingSword_Buckler/krucke.png"),
                new HemaMoveData("Half-Shield", "Halpschilt", "The sword's forte is drawn in tight behind the buckler so it doubles as a second shield, ready to snipe at the hand or arm.", AttackZone.HighRight, HemaMoveTier.Intermediate, "ArmingSword_Buckler/half-shield.png"),
                new HemaMoveData("Special Ward", null, "A raised guard at the right shoulder, cocked for a downward diagonal cut.", AttackZone.HighRight, HemaMoveTier.Intermediate, "ArmingSword_Buckler/special-ward.png"),
                new HemaMoveData("Buckler Cover", null, "Hold the buckler square to their weapon hand, sword ready behind it - the basic defensive stance before any exchange.", AttackZone.HighLeft, HemaMoveTier.Beginner),
                new HemaMoveData("Feint and Snipe", null, "Feint a cut from Special Ward; when they lift to block, snap Half-Shield's snipe into their exposed hand instead.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Underhook", null, "Feint an overhead cut from Special Ward; when they lift the buckler, drop the cut under into their leading leg.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Snipe and Withdraw", null, "Snipe at their hand from Half-Shield, then withdraw immediately back behind the buckler before they can answer.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Bind, Crutch, Counter", null, "Meet their cut with Krucke's crossed parry, hold the bind, then drive Long Point home as they try to disengage.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Ward, Bind, Snipe", null, "Meet their cut from First Ward, hold the bind with Krucke, then snipe their hand as they try to free their blade.", AttackZone.HighRight, HemaMoveTier.Advanced),
            },
            // No dedicated medieval fechtbuch covers arming sword + round/Norse-style shield (unlike
            // buckler's I.33 or longsword's Liechtenauer tradition) - these are generic, unsourced.
            ["Sword_Shield"] = new List<HemaMoveData>
            {
                new HemaMoveData("Shield Block High", null, "Shield raised to intercept a downward cut aimed at the head or shoulder from the left.", AttackZone.HighLeft, HemaMoveTier.Beginner),
                new HemaMoveData("Overhand Cut", null, "Downward diagonal cut from the right shoulder while the shield covers the body's left side.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Shield Advance", null, "Lead with the shield edge-on, sword cocked behind it, and step forward to close distance safely.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Shield Punch", null, "The shield's boss or rim is punched into the opponent to disrupt them, opening a following thrust.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Rising Leg Cut", null, "Rising cut at the opponent's exposed leg while the shield covers against a counter.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Punch and Cut", null, "Punch the shield boss into them to break their guard, then follow immediately with the Overhand Cut.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Chop", null, "Feint the Overhand Cut high; when the shield lifts, drop the real cut into the leg instead.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Block, Punch, Finish", null, "Take their cut on Shield Block High, punch them off-balance with the shield, then finish with Rising Leg Cut as they stumble.", AttackZone.LowRight, HemaMoveTier.Advanced),
                new HemaMoveData("Cover, Punch, Chop", null, "Take their cut on Shield Block High, punch to stagger them, then finish with the Overhand Cut before they recover.", AttackZone.HighRight, HemaMoveTier.Advanced),
            },
            // Sourced from Hans Talhoffer's 1467 Fechtbuch (Cod.icon.394a) - real Liechtenauer-tradition
            // names, scaled up to two-handed greatsword mechanics per Talhoffer's own longsword plates
            // (no Commons-hosted Meyer zweihänder plate exists beyond one unrelated Dusack woodcut).
            ["Greatsword"] = new List<HemaMoveData>
            {
                new HemaMoveData("Roof Guard Cut", "Oberhau vom Tag", "Strike straight down from the high \"roof\" guard with full body weight behind the cut.", AttackZone.HighRight, HemaMoveTier.Beginner, "Greatsword/vom-tag.png"),
                new HemaMoveData("Wrath Point", "Zornort", "When the opponent doesn't yield at the bind after your wrath cut, let your point run straight up the crossed blades into their chest.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Greatsword/zornort.png"),
                new HemaMoveData("Winding", "Winden", "Rotate the blade at the bind to keep your edge and point threatening the opponent while staying in contact with their sword.", AttackZone.HighLeft, HemaMoveTier.Intermediate, "Greatsword/winden.png"),
                new HemaMoveData("Sword-Wrestling", "Ringen am Schwert", "When blades lock up too close to cut, grapple with the hilt and your body to lever or throw the opponent.", AttackZone.LowLeft, HemaMoveTier.Intermediate, "Greatsword/ringen-am-schwert.png"),
                new HemaMoveData("Cross Cut", "Zwerchhau", "Turn the greatsword flat and sweep it horizontally into the side of the opponent's head or their incoming cut.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Greatsword/zwerchhau.png"),
                new HemaMoveData("Half-Sword Bind", "Halbschwert", "Grip partway up your own blade with the off hand for extra leverage and control at very close range.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Greatsword/halbschwert.png"),
                new HemaMoveData("Guard Change", null, "Shift smoothly between Roof Guard and a lower ready stance as you close distance, staying unpredictable.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Feint and Drop", null, "Feint the Roof Guard Cut at their head; when they lift to block, drop the cut into a rising strike at their legs.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Half-Sword", null, "Feint the Roof Guard Cut; when they commit to block, collapse to Half-Sword Bind and drive the thrust in close.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Bind Escalation", null, "Cut into the bind; if they hold strong, Winden for the Wrath Point thrust; if they still resist, drop to Sword-Wrestling to finish at the hilt.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Cut, Wind, Wrestle", null, "Cut into the bind, Winden for the thrust if they hold, then drop to Sword-Wrestling if they still won't yield.", AttackZone.LowLeft, HemaMoveTier.Advanced),
                new HemaMoveData("Cross and Crash", null, "Cross Cut to open the bind, then crash straight into Sword-Wrestling the instant blades tangle at close range.", AttackZone.LowLeft, HemaMoveTier.Advanced),
            },
            // Sourced from Johannes Lecküchner's "Kunst des Messerfechtens" (Cgm 582, completed 1482) -
            // the standard Wiktenauer edition. Only one Cgm 582 page is on Commons and it's an unrelated
            // wrestling scene, so 5 of 6 single-technique moves here have no image; Lecküchner's other
            // surviving manuscript is confirmed text-only. Long Point uses a different, independently
            // public-domain German fencing manuscript (the "Gladiatoria" group) that predates Lecküchner.
            ["Messer"] = new List<HemaMoveData>
            {
                new HemaMoveData("Cross Cut", "Zwerchhau", "Cut horizontally across the opponent's incoming attack to intercept it and land on their head or arms in the same motion.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Middle Cut", "Mittelhau", "A flatter, horizontal cut aimed at the opponent's midsection or hands as they close the distance.", AttackZone.LowRight, HemaMoveTier.Beginner),
                new HemaMoveData("Basic Guard", null, "Hold the messer forward at chest height, point toward their face, ready to cut from either side.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Changing Cut", "Wechselhau", "Start a cut toward one opening but let it switch to the other side in flight, so the opponent's parry meets empty air.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Plunging Cut", "Sturzhau", "Drop a steep, heavy cut almost straight down onto the opponent's head from a raised guard.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Tick Cut", "Zeckhau", "A quick, short snapping cut thrown mainly to provoke or distract the opponent into reacting.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Long Point", "Langort", "Extend the messer straight out toward the opponent's face to hold them at bay and threaten an immediate thrust.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Messer/langort.png"),
                new HemaMoveData("Feint and Switch", null, "Feint Plunging Cut at the head; when they lift to block, switch to Changing Cut on the opposite side.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Middle Cut", null, "Feint Plunging Cut at the head; when they lift, drop into Middle Cut at their exposed ribs.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Provoke and Punish", null, "Throw Tick Cut to bait a reaction, then finish with Long Point's thrust as they open the line.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Tick, Switch, Finish", null, "Provoke with Tick Cut, switch lines with Changing Cut when they react, then finish with the Plunging Cut.", AttackZone.HighLeft, HemaMoveTier.Advanced),
            },
            // Sourced from Hans Talhoffer's 1467 Fechtbuch (Cod.icon.394a), pollaxe/"Mordaxt" section.
            ["Poleaxe"] = new List<HemaMoveData>
            {
                new HemaMoveData("Overhead Axe Cut", null, "Swing the axe blade down onto the opponent's head while they fall back into a low ready guard.", AttackZone.HighRight, HemaMoveTier.Beginner, "Poleaxe/overhead-axe-cut.png"),
                new HemaMoveData("Ready Stance", null, "Hold the poleaxe diagonally across your body, both hands ready to strike or reverse grip in an instant.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Murder-Strike", "Mordschlag", "Reverse your grip and swing the poleaxe so its heavy head/haft end, not the blade, smashes into the opponent.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Poleaxe/mordschlag.png"),
                new HemaMoveData("Armored Bind and Thrust", null, "Close into a bind against the opponent's polearm, then drive your spike into the gap at their visor.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Poleaxe/armored-bind-thrust.png"),
                new HemaMoveData("Follow-Up Strike", null, "After the opponent parries your first strike, immediately wind the poleaxe overhead into a second blow before they recover.", AttackZone.HighLeft, HemaMoveTier.Intermediate, "Poleaxe/follow-up-strike.png"),
                new HemaMoveData("Roof Strike", null, "Cut down from a raised high guard while the opponent holds a lower guard ready to counter.", AttackZone.HighRight, HemaMoveTier.Intermediate, "Poleaxe/roof-strike.png"),
                new HemaMoveData("Spike Thrust", null, "Raise the poleaxe overhead and drive its top spike straight down into the opponent.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Poleaxe/spike-thrust.png"),
                new HemaMoveData("Feint and Reverse", null, "Feint the Overhead Axe Cut; when they commit to block, reverse your grip into the Murder-Strike instead.", AttackZone.HighRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Spike", null, "Feint the Overhead Axe Cut; when they commit to block, reverse into the Spike Thrust at the visor gap instead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Bind, Follow, Finish", null, "Close into Armored Bind and Thrust; if they parry, chase with Follow-Up Strike, then finish with Spike Thrust to the visor gap.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Roof, Bind, Murder", null, "Cut from Roof Strike to draw their guard, bind if they parry, then reverse grip into the Murder-Strike to finish.", AttackZone.HighRight, HemaMoveTier.Advanced),
            },
            // Sourced from Fiore dei Liberi's Fior di Battaglia, Getty MS Ludwig XV 13 (c. 1404-10),
            // the on-foot lance section (fol. 39r-40r) - these are guards that each end in a thrust,
            // which is genuinely how the source treats the spear, not a lack of variety on our part.
            ["Spear"] = new List<HemaMoveData>
            {
                new HemaMoveData("Full Iron Gate", "Tutta Porta di Ferro", "Wait with the spear held low, beat the opponent's spear off-line as you step, then thrust.", AttackZone.Thrust, HemaMoveTier.Beginner, "Spear/full-iron-gate.png"),
                new HemaMoveData("Middle Iron Gate", "Mezza Porta di Ferro", "Hold the spear shortened at waist height, beat aside a longer weapon, and drive your point home in the same step.", AttackZone.Thrust, HemaMoveTier.Beginner, "Spear/middle-iron-gate.png"),
                new HemaMoveData("Right Window Guard", "Posta di Finestra Destra", "Hold the spear high on your right, ready to beat aside a longer spear and put the point into the face or chest.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Spear/right-window-guard.png"),
                new HemaMoveData("Boar's Tusk Guard", "Posta di Dente di Zenghiaro", "Step off-line onto your lead foot and thrust from this low left-side guard, keeping your spear clear of theirs.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Spear/boars-tusk-guard.png"),
                new HemaMoveData("True Cross Guard", "Posta di Vera Croce", "When the opponent closes too near, step your front foot back, beat their spear away to your right, and land your thrust first.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Spear/true-cross-guard.png"),
                new HemaMoveData("Left Window Guard", "Posta di Fenestra Sinistra", "Carry the point high and arms low, step off-line to the left, and drive the thrust straight into the face.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Spear/left-window-guard.png"),
                new HemaMoveData("Basic Thrust", null, "Drive the spear straight down the centerline from a neutral stance, keeping your rear hand anchored for control.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Feint and Switch Line", null, "Feint the thrust from Right Window; when they move to beat it aside, drop to Boar's Tusk and thrust the low line instead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Cross", null, "Feint the thrust from Boar's Tusk; when they move to beat it, switch to True Cross and thrust from the other line.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Beat, Feint, Finish", null, "Beat their spear off-line from Full Iron Gate, feint high from Left Window, then finish the real thrust low from True Cross.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Gate, Window, Finish", null, "Beat their spear from Middle Iron Gate, feint high from Right Window, then finish low from Boar's Tusk.", AttackZone.Thrust, HemaMoveTier.Advanced),
            },
            // Silver's Paradoxes of Defence and Swetnam's Schoole have no illustrated plates. Fiore's
            // Fior di Battaglia has one illustrated folio (8v) of a short stick ("bastoncello") used
            // defensively against a grab or dagger, not a full two-handed quarterstaff cutting system -
            // used here since it's the only genuinely illustrated staff source, hence the Thrust-heavy list.
            ["Staff"] = new List<HemaMoveData>
            {
                new HemaMoveData("Neck Bind", "Bastoncello", "Jam the short staff across the back of the opponent's neck and lever them down to the ground.", AttackZone.Thrust, HemaMoveTier.Beginner, "Staff/neck-bind.png"),
                new HemaMoveData("Leg Trap Throw", "Bastoncello", "Wedge the staff up between the opponent's legs and lever it to flip them backward off their feet.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Staff/leg-catch.png"),
                new HemaMoveData("Sixth Master's Cover", "Rimedio", "Block an incoming dagger thrust with the staff and rise immediately to grapple.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Staff/dagger-cover-outside.png"),
                new HemaMoveData("Eighth Master's Cover", "Rimedio", "Block a dagger thrust from the same seated position, then stand and counter.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Staff/dagger-cover-inside.png"),
                new HemaMoveData("Ready Grip", null, "Hold the staff two-handed at chest height, hands a forearm's length apart, ready to jam or lever in either direction.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("Cover and Trap", null, "Cover the incoming dagger thrust, then immediately step in for the Leg Trap Throw before they recover.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Trap", null, "Feint the Neck Bind; when they brace against it, drop instead into the Leg Trap Throw.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Cover, Bind, Throw", null, "Block their dagger thrust with Sixth Master's Cover, trap their arm, then finish with Neck Bind to put them on the ground.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Cover, Trap, Bind", null, "Block their thrust with Eighth Master's Cover, trap the arm immediately, then finish with the Neck Bind takedown.", AttackZone.Thrust, HemaMoveTier.Advanced),
            },
            // Sourced from Fiore dei Liberi's Fior di Battaglia, Getty MS Ludwig XV 13, fol. 9v-10v.
            ["Dagger"] = new List<HemaMoveData>
            {
                new HemaMoveData("Fendente Strike", "Fendente", "Bring the dagger straight down in an overhead strike that can land anywhere from the elbow to the crown of the head.", AttackZone.HighRight, HemaMoveTier.Beginner, "Dagger/fendente-strike.png"),
                new HemaMoveData("Basic Guard", null, "Hold the dagger low and forward, blade angled up, ready to catch an incoming grab or stab.", AttackZone.Thrust, HemaMoveTier.Beginner),
                new HemaMoveData("First Master's Disarm", "Rimedio", "Catch the attacker's stabbing arm and twist their wrist down until the dagger drops out of their grip.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Dagger/first-master-disarm.png"),
                new HemaMoveData("Arm-Wrap Counter-Thrust", null, "Wind your arm around the attacker's dagger arm, then drive your own point straight into their chest.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Dagger/arm-wrap-thrust.png"),
                new HemaMoveData("Middle Bind", "Mezana Ligadura", "Trap the attacker's knife arm tight against your body, ready to break it or throw them down.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Dagger/middle-bind.png"),
                new HemaMoveData("Middle Bind Counter", null, "Break out of the opponent's arm-bind and drive your forearm into them to reverse control.", AttackZone.Thrust, HemaMoveTier.Intermediate, "Dagger/middle-bind-counter.png"),
                new HemaMoveData("Bind and Counter", null, "Trap their arm in Middle Bind; if they fight it, flow into the Middle Bind Counter to reverse control.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Bind", null, "Feint the Fendente Strike; when they flinch to block, drop straight into the Middle Bind instead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Catch, Wrap, Finish", null, "Catch their stab with First Master's Disarm, wrap your arm around theirs, then drive the Arm-Wrap Counter-Thrust home.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Strike, Wrap, Bind", null, "Feint the Fendente Strike, wrap into the Arm-Wrap Counter-Thrust when they cover, then finish trapping with the Middle Bind.", AttackZone.Thrust, HemaMoveTier.Advanced),
            },
            // No dedicated medieval fechtbuch covers a one-handed axe (Fiore's azza material is a
            // two-handed armored poleaxe) - these are generic, unsourced.
            ["Axe"] = new List<HemaMoveData>
            {
                new HemaMoveData("Overhead Chop", null, "A hard diagonal downward chop with the axe head, driven from the right shoulder.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Ready Stance", null, "Hold the axe cocked at shoulder height, haft angled back, ready to chop or thrust in one motion.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Hooking Strike", null, "A rising diagonal strike from the left that uses the axe blade's edge to hook past the guard.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Spike Thrust", null, "A straight thrust with the back spike or beak of the axe head into the centerline.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Hook", null, "Feint the Overhead Chop; when they lift to block, hook the Hooking Strike into their exposed side instead.", AttackZone.LowLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Spike", null, "Feint the Overhead Chop; when they lift to block, drive the Spike Thrust into their centerline instead.", AttackZone.Thrust, HemaMoveTier.Intermediate),
                new HemaMoveData("Chop, Hook, Finish", null, "Chop overhead to draw their guard up, hook in low, then finish with the Spike Thrust to the centerline.", AttackZone.Thrust, HemaMoveTier.Advanced),
                new HemaMoveData("Chop, Spike, Hook", null, "Chop overhead to draw their guard, thrust the spike when they cover high, then hook low if they retreat.", AttackZone.LowLeft, HemaMoveTier.Advanced),
            },
            // No dedicated one-handed mace treatise survives the way longsword or dagger material
            // does - blunt weapons appear mostly within armored/poleaxe fechtbuch material. These are
            // built on the well-documented core idea of blunt weapons against armor: an edge does
            // nothing to plate, so target joints/gaps and rely on impact force, not a cutting line.
            ["Mace"] = new List<HemaMoveData>
            {
                new HemaMoveData("Overhead Strike", null, "A committed overhead blow with the mace head, aimed at the crown or shoulder where impact transmits best.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Ready Stance", null, "Hold the mace cocked back at shoulder height, weight balanced, ready to commit fully into the strike.", AttackZone.HighRight, HemaMoveTier.Beginner),
                new HemaMoveData("Joint Strike", null, "Target the elbow or knee joint directly - armor plates there are smaller and the impact is harder to absorb.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Visor Strike", null, "A rising strike aimed at the helmet's visor or eye-slit, one of the few open gaps on a fully armored opponent.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Joint", null, "Feint the Overhead Strike; when they raise their guard to block, drop the real blow into the exposed knee or elbow instead.", AttackZone.LowRight, HemaMoveTier.Intermediate),
                new HemaMoveData("Feint and Visor", null, "Feint the Overhead Strike low; when they lower their guard to cover it, rise into the Visor Strike instead.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
                new HemaMoveData("Strike, Joint, Finish", null, "Commit the Overhead Strike to draw their guard up, then finish with the Joint Strike while they're still recovering.", AttackZone.LowRight, HemaMoveTier.Advanced),
            },
        };

        private static readonly List<HemaMoveData> DefaultStyle = new List<HemaMoveData>
        {
            new HemaMoveData("High Cut",  null, "Descending diagonal cut from an over-guard.", AttackZone.HighRight, HemaMoveTier.Beginner),
            new HemaMoveData("Low Cut",   null, "Rising diagonal cut from below.", AttackZone.LowRight, HemaMoveTier.Beginner),
            new HemaMoveData("Reverse Cut", null, "Diagonal cut to the opposite side of the head.", AttackZone.HighLeft, HemaMoveTier.Intermediate),
            new HemaMoveData("Thrust",    null, "Direct point strike.", AttackZone.Thrust, HemaMoveTier.Intermediate),
        };

        // Matches the tier breakpoints implied by HemaRatingMapper's named profiles
        // (Beginner @ 0, Club Fighter @ 1200, World Class @ 2200) rounded to clean thirds.
        public static HemaMoveTier TierForRating(float rating)
        {
            if (rating < 800f) return HemaMoveTier.Beginner;
            if (rating < 1600f) return HemaMoveTier.Intermediate;
            return HemaMoveTier.Advanced;
        }

        public static List<HemaMoveData> GetMoves(string styleName, HemaMoveTier tier)
        {
            List<HemaMoveData> all = (!string.IsNullOrEmpty(styleName) && Styles.TryGetValue(styleName, out List<HemaMoveData> moves))
                ? moves
                : DefaultStyle;

            List<HemaMoveData> filtered = all.FindAll(m => m.tier == tier);
            return filtered.Count > 0 ? filtered : all;
        }

        public static IEnumerable<string> StyleNames => Styles.Keys;
    }
}
