namespace TheIronTrial
{
    internal class Program
    {
        // CONSTANT VARIABLES
        const int REDUCED_HEALTH = 75;   // The father starts with 75% health because he was hurt in the mage war.
        const int REDUCED_MANA = 25;     // The father starts with 25% mana because he used magic in the mage war.
        const int MAXIMUM_STAT = 100;    // Health and mana should not go higher than 100%.
        const int MINIMUM_STAT = 0;      // Health and mana should not go lower than 0%.

        // Sound effect that will play in the game.
        const int SOUND_SELECT = 1;      // Sound for choosing a menu option.
        const int SOUND_SUCCESS = 2;     // Sound for a successful action.
        const int SOUND_DANGER = 3;      // Sound for a dangerous moment.
        const int SOUND_GAME_OVER = 4;   // Sound for losing the game.

        // GLOBAL VARIABLES
        static int fatherHealth = REDUCED_HEALTH;
        static int fatherMana = REDUCED_MANA;

        // If the player does not choose names, the game will use these default names.
        static string fatherName = "Alastair";
        static string childName = "Callum";

        // This bool controls the main menu loop. This will keep running when this is true.
        static bool gameRunning = true;

        // Runs the main menu loop until the player chooses to exit.
        static void Main()
        {
            while (gameRunning)
            {
                OpeningScreen();
            }

        }

        // Safely reads a numbered menu choice and keeps prompting until the player enters a valid option.
        // When the player types "quit game" during story mode, the game returns to the main menu.
        static int ReadChoice(int minimum, int maximum)
        {
            // This loop keeps asking until the player enters a valid number.
            while (true)
            {
                // The ?? "" part changes null into an empty string so the program does not crash.
                string input = Console.ReadLine() ?? "";

                // Trim removes extra spaces before and after the input.
                input = input.Trim();

                // If the player types "quit game", return to the main menu. ToLower makes this work even if the player uses capital letters.
                if (input.ToLower() == "quit game")
                {
                    Console.Clear();
                    ResetStats();
                    return -1;
                }

                // TryParse checks whether the input can be changed into an integer.
                int choice;
                bool isNumber = int.TryParse(input, out choice);

                // The choice is valid only when it is a number inside the allowed range.
                if (isNumber && choice >= minimum && choice <= maximum)
                {
                    PlaySoundEffect(SOUND_SELECT);
                    return choice;
                }

                // If the input was invalid, explain what the player must type.
                WriteColored($"Please enter a number from {minimum} to {maximum}.", ConsoleColor.Yellow);
                Console.Write(">> ");
            }
        }

        // Reads a character name and falls back to a default when the player leaves the input blank.
        static string ReadName(string fallbackName)
        {
            string input = Console.ReadLine() ?? "";

            input = input.Trim();

            // If the player pressed Enter without typing a name, use the backup name.
            if (input == "")
            {
                return fallbackName;
            }

            // Otherwise, use the name the player typed.
            return input;
        }

        // Writes one line in a temporary console color, then restores the previous color.
        static void WriteColored(string message, ConsoleColor color)
        {
            // Save the current color so it can be restored after printing.
            ConsoleColor originalColor = Console.ForegroundColor;

            // Change the text color for this message.
            Console.ForegroundColor = color;
            Console.WriteLine(message);

            // Change the text color back to what it was before.
            Console.ForegroundColor = originalColor;
        }

        // Displays successful actions in green and plays the success sound effect.
        static void WriteSuccess(string message)
        {
            PlaySoundEffect(SOUND_SUCCESS);
            WriteColored(message, ConsoleColor.Green);
        }

        // Displays the standard game-over message in red and plays the failure sound effect.
        static void WriteGameOver()
        {
            PlaySoundEffect(SOUND_GAME_OVER);
            WriteColored("GAME OVER. BAD ENDING...", ConsoleColor.Red);
        }

        static void TypewriterLine(string message, ConsoleColor color, int delayMilliseconds)
        {
            // Save the current console color before changing it.
            ConsoleColor originalColor = Console.ForegroundColor;

            // Change the color for this dramatic line.
            Console.ForegroundColor = color;

            // Print every letter one at a time.
            foreach (char letter in message)
            {
                Console.Write(letter);
                Thread.Sleep(delayMilliseconds);
            }

            // Move to the next line and restore the old color.
            Console.WriteLine();
            Console.ForegroundColor = originalColor;
        }

        // Plays short console beep patterns for menu selection, success, danger, and game-over moments.
        static void PlaySoundEffect(int effect)
        {
            try
            {
                // Console.Beep works on Windows, so skip sounds on other operating systems.
                if (!OperatingSystem.IsWindows())
                {
                    return;
                }

                // Choose the beep pattern based on the sound number.
                switch (effect)
                {
                    case SOUND_SELECT:
                        Console.Beep(800, 80);
                        break;
                    case SOUND_SUCCESS:
                        Console.Beep(900, 90);
                        Console.Beep(1200, 120);
                        break;
                    case SOUND_DANGER:
                        Console.Beep(220, 180);
                        break;
                    case SOUND_GAME_OVER:
                        Console.Beep(180, 250);
                        Console.Beep(120, 350);
                        break;
                }
            }
            catch
            {
               
            }
        }

        // Shows the title screen and prompts the user to choose between option 1,2 or 3.
        static void OpeningScreen()
        {
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine("                                     *              MAGISTERIUM:             *");
            Console.WriteLine("                                     *             The Iron Trial            *");
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine();

            Console.WriteLine("                                                     Main Menu:");
            Console.WriteLine();
            Console.WriteLine("                                                  1. Start Game");
            Console.WriteLine("                                    2. View Game Instructions (Highly Advised)");
            Console.WriteLine("                                                  3. Exit Game");
            Console.WriteLine();
            Console.Write(">> ");

            int choice = ReadChoice(1, 3); //This registers the choices given to the player on the Main Menu as integers.
            if (choice == -1) return;

            switch (choice) //THIS IS THE LIST OF PROGRAMMES TO BE EXECUTED DEPENDING ON THE PLAYER CHOICE.
            {
                case 1:
                    Console.Clear(); //Clears the screen then executes the following program
                    StartGame();
                    break;
                case 2:
                    Console.Clear();
                    ShowInstructions();
                    break;
                case 3:
                    Console.Clear();
                    gameRunning = false; //This prompts the code to stop running the game and exit.
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Wow, didn't think I would have to spell it out for you. Please select 1, 2, or 3."); //Only shows when the user chooses outside the given options.
                    Console.WriteLine();
                    break;
            }

        }

        // Begins the prologue, collects the father's name, and lets the player choose how he approaches the cave.
        static void StartGame()
        {
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine("                                     *                 PROLOGUE              *");
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("From a distance of the shantytown of La Rinconada,");
            Console.WriteLine("a man struggling up the white face of the glacier climbs toward a cave.");
            Console.WriteLine("Inside are those too old to fight, the injured and the sick,");
            Console.WriteLine("mothers of very young children who could not be left.");
            Console.WriteLine();
            Console.WriteLine("The man’s name was... ");
            Console.WriteLine("Please enter your character’s name:");
            Console.Write(">> ");

            fatherName = ReadName("Alastair"); //Gives the player the option to input a name of their choice.

            Console.Clear();
            Console.WriteLine("The man’s name was {0} Hunt and he was a mage assigned to fight in the MAGE WAR.", fatherName);
            Console.WriteLine("He shaped and molded the frozen substance of the glacier under his hands as he climbed.");
            Console.WriteLine("Handholds and footholds appeared as he inched his way upward.");
            Console.WriteLine("By the time he reached the cave, midway up the glacier, he was half frozen and fully exhausted.");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("What does {0} do?", fatherName); //FIRST OPTION OF THE GAME.
            Console.WriteLine("1. Rest to regain strength");
            Console.WriteLine("2. Enter the cave");
            Console.WriteLine();
            Console.Write(">> ");

            int choice = ReadChoice(1, 2);
            if (choice == -1) return;

            if (choice == 1)
            {
                Console.Clear();
                fatherMana += 35;   // Gain 35% mana
                fatherHealth -= 45; // Lose 45% health

                // Keep the stat values inside the normal 0% to 100% range.
                if (fatherMana > MAXIMUM_STAT) fatherMana = MAXIMUM_STAT;
                if (fatherHealth < MINIMUM_STAT) fatherHealth = MINIMUM_STAT;

                Console.WriteLine("{0} catches his breath, gaining +35% mana but losing -45% health to frostbite.", fatherName);
                DisplayStatus();
                Console.WriteLine("As he rests, the screams of the civilians haunt him.");
                Console.WriteLine("He rushes on before his mind can imagine something worse.");
            }
            else if (choice == 2) //Unlike choice 1, in choice 2 your health and mana do not change.
            {
                Console.Clear();
                Console.WriteLine("The cave itself opened like a mouth in the side of the mountain, impossible to see from above or below.");
                Console.WriteLine("{0} pulled himself over its edge and took a deep breath,", fatherName);
                Console.WriteLine("cursing himself for not getting there sooner, for allowing himself to be tricked.");
                DisplayStatus();
            }

            Console.WriteLine();
            Console.WriteLine("As one of the people hidden in the cave was his wife Sarah and their infant son.");
            Console.WriteLine("Master Mo was the one who insisted that the cave should be used as a hideout,");
            Console.WriteLine("as their village would soon turn into a battleground when the ENEMY OF DEATH appears with his Chaos-Ridden minions.");
            Console.WriteLine("And {0} trusted her. Only when the ENEMY did not show up, did he realize his mistake.", fatherName);
            Console.WriteLine();

            // Transition into Chaos Battle
            ChaosRiddenBattle();

        }
        // Handles the cave battle choice against the Chaos-Ridden and branches to survival or game-over outcomes.
        static void ChaosRiddenBattle()
        {
            Console.WriteLine("Where there was supposed to be sounds of children wailing,");
            Console.WriteLine("low buzz of nervous conversation and the hum of subdued magic...");
            Console.WriteLine("Instead, cave walls that used to be white ice are splattered with blood.");
            Console.WriteLine("The hidden civilians lie among the Chaos-Ridden.");
            Console.WriteLine();
            Console.WriteLine("Unfortunately, some of the ENEMY's Chaos-Riddens have survived and are attacking!");
            Console.WriteLine();
            Console.WriteLine("What does {0} do?", fatherName);
            Console.WriteLine("1. Summon ice magic and freeze the chaos-minions");
            Console.WriteLine("2. Summon fire magic and burn them alive");
            Console.WriteLine("3. Summon wind magic and suffocate them");
            Console.WriteLine();
            Console.Write(">> ");

            int choice = ReadChoice(1, 3);
            if (choice == -1) return;

            if (choice == 1)
            {
                Console.Clear();

                // If choice 1 was picked → higher mana cost
                if (fatherMana >= 25 && fatherHealth > 0)
                {
                    if (fatherMana >= 60) // Rested earlier, gained extra mana
                    {
                        fatherMana -= 30;
                        WriteSuccess($"{fatherName} summons ice magic, consuming 30% mana to freeze the Chaos-Ridden.");
                    }
                    else
                    {
                        // If choice 2 was picked → mana cost is lower, but sacrificing high health cost.
                        fatherMana -= 15;
                        fatherHealth -= 25;
                        WriteSuccess($"{fatherName} summons ice magic, consuming 15% mana but losing 25% health from fatigue.");
                    }

                    // Keep the stat values inside the normal 0% to 100% range.
                    if (fatherMana < MINIMUM_STAT) fatherMana = MINIMUM_STAT;
                    if (fatherHealth < MINIMUM_STAT) fatherHealth = MINIMUM_STAT;

                    DisplayStatus(); //displaying the player's health and mana status.
                    ContinueStory(); // Transitioning to ContinueStory.
                    // Continue story here...

                }
                else
                {
                    Console.WriteLine("{0} tries to summon ice magic, but lacks the strength. The Chaos-Ridden overpower him.", fatherName);
                    WriteGameOver();
                    Console.WriteLine();
                    Console.WriteLine("Press any key to go to Main Menu.");
                    ResetStats();
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }
            }
            else if (choice == 2)
            {
                Console.Clear();
                Console.WriteLine("{0} summons fire magic, but the chaos-ridden proceed to attack,", fatherName);
                Console.WriteLine("burning everything in the cave including you.");
                Console.WriteLine("And that is how the tragedy of La Rinconada Cave came to be.");
                Console.WriteLine();
                WriteGameOver();
                Console.WriteLine("Press any key to return to Main Menu.");
                ResetStats();
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else if (choice == 3)
            {
                Console.Clear();
                Console.WriteLine("{0} summons wind magic to suffocate the Chaos-Riddens,", fatherName);
                Console.WriteLine("but that does not help as the Chaos-Ridden overpower him.");
                Console.WriteLine("What is already dead, cannot be suffocated by lack of air.");
                Console.WriteLine();
                WriteGameOver();
                Console.WriteLine("Press any key to return to Main Menu.");
                ResetStats();
                Console.ReadKey();
                Console.Clear();
                return;
            }
        }

        // Prints the father's current health and mana values after choices that change his stats.
        static void DisplayStatus()
        {
            Console.WriteLine();
            Console.WriteLine("***************************");
            Console.WriteLine($"* Health: {fatherHealth}% | Mana: {fatherMana}% *");
            Console.WriteLine("***************************");
            Console.WriteLine();

        }

        // Continues the prologue after the cave battle, names the child, and branches into the main or alternate story.
        static void ContinueStory() //If the player has made the right choices, they reach this part of the story
        {
            Console.WriteLine();
            Console.WriteLine("With the ENEMY's minions frozen behind him, {0} pushed deeper into the glowing cave.", fatherName);
            Console.WriteLine("The silence was worse than battle: bodies, blood, and no sign of Sarah or their son.");
            Console.WriteLine("Then, against the cloudy wall of ice, he saw her.");
            Console.WriteLine();
            Console.WriteLine("Sarah.");
            Console.WriteLine("He found her lying in the very back, against a cloudy wall of ice.");
            Console.WriteLine("But where was their son? Where was...");
            Console.WriteLine();
            Console.WriteLine("What will the child's name be?");
            Console.Write(">> ");
            childName = ReadName("Call"); //prompt the player to enter child's name.
            Console.Clear();

            Console.WriteLine("Where was {0}?", childName);
            Console.WriteLine();
            Console.WriteLine("A dagger was clutched in Sarah’s right hand. Its name was Semiramis.");
            Console.WriteLine("Then a thin cry cut through the cave. A child.");
            Console.WriteLine();
            Console.WriteLine("Mini-Game: Follow the Cry");
            Console.WriteLine("The sound echoes through the cave. Which way does {0} search?", fatherName);
            Console.WriteLine("1. Toward the cave entrance.");
            Console.WriteLine("2. Behind the frozen Chaos-Ridden.");
            Console.WriteLine("3. Deeper into the dead end.");
            Console.Write(">> ");

            int cryChoice = ReadChoice(1, 3);
            if (cryChoice == -1) return;
            Console.Clear();

            if (cryChoice == 1)
            {
                Console.WriteLine("{0} follows the cry toward the cave entrance and finds a woven blanket.", fatherName);
            }
            else if (cryChoice == 2)
            {
                Console.WriteLine("{0} checks behind the frozen bodies first, losing precious seconds before the cry pulls him back.", fatherName);
            }
            else if (cryChoice == 3)
            {
                Console.WriteLine("{0} searches the dead end, then hears the cry again from the entrance and turns back.", fatherName);
            }
            Console.WriteLine("Under the blanket was his infant son.");
            Console.WriteLine();
            Console.WriteLine("The boy looked up at him with wide gray eyes and opened his mouth to scream.");
            Console.WriteLine("When the blanket fell aside, {0} could see why.", fatherName);
            Console.WriteLine("The baby’s left leg hung at a terrible angle, like a snapped tree branch.");
            Console.WriteLine("{0} had only enough earth magic left to dull some of the pain.", fatherName);
            Console.WriteLine("He rewrapped his son tightly in the blanket, and went to where Sarah was laying.");
            Console.WriteLine("He whispered...");
            Console.WriteLine();
            Console.WriteLine("What did {0} say to Sarah?", fatherName);
            Console.WriteLine("1. \"Why did you leave me to be a single father?\"");
            Console.WriteLine("2. \"I’ll tell him how you died protecting him. I will raise him to remember how brave you were.\"");
            Console.WriteLine("3. \"I promise to take care of him and give him a normal life.\"");
            Console.WriteLine();
            Console.Write(">> ");

            int whisperChoice = ReadChoice(1, 3); //Prompt the user to choose dialogue.
            if (whisperChoice == -1) return;
            Console.Clear();

            if (whisperChoice == 1)
                Console.WriteLine($"He whispered \"Why did you leave me to be a single father?\"");
            else if (whisperChoice == 2)
                Console.WriteLine($"He whispered \"I’ll tell him how you died protecting him. I will raise him to remember how brave you were.\"");
            else if (whisperChoice == 3)
                Console.WriteLine($"He whispered \"I promise to take care of him and give him a normal life.\"");

            Console.WriteLine();
            Console.WriteLine("He held the child more closely to his side and reached to take Semiramis from her hand.");
            WriteColored("Semiramis has been added to your invetory.", ConsoleColor.Green);
            Console.WriteLine("When he did, he saw that the ice near the blade was strangely marked.");
            Console.WriteLine("Sarah had carved words into the ice with the last of her strength.");
            PlaySoundEffect(SOUND_DANGER);
            TypewriterLine("KILL THE CHILD", ConsoleColor.Red, 90);
            Console.WriteLine();
            Console.WriteLine("CAUTION: You are about to make a decision that will impact how the story proceeds."); //This part of the story has a major influence on which path the story will head.
            Console.WriteLine("Choose carefully, your first Trial starts now.");
            Console.WriteLine();
            Console.WriteLine("What does {0} do with this warning from Sarah?", fatherName);
            Console.WriteLine("1. Sarah must have written that for a reason. KILL THE CHILD and prevent possible future deaths.");
            Console.WriteLine("2. How can Sarah ask such a thing? Save your infant child and start anew, far from magic.");
            Console.WriteLine();
            Console.Write(">> ");

            int trialChoice = ReadChoice(1, 2);
            if (trialChoice == -1) return;
            Console.Clear();

            if (trialChoice == 1) //This option leads to an alternate ending.
            {
                Console.WriteLine("As much as it pains you, you obey Sarah’s death wish.");
                Console.WriteLine("But you get caught by Master Mo and a few mages following her.");
                Console.WriteLine("You then get sentenced to imprisonment in the deepest depths of the MAGISTERIUM for life.");
                Console.WriteLine("The prestigious mage you once were is gone. What will happen next?");
                Console.WriteLine();
                Console.WriteLine("END OF PROLOGUE...");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Press any Key to continue to the Alternate Story...");
                Console.ReadKey();
                AlternateStory(); // <-- Call the new method here

            }
            else if (trialChoice == 2) //This ending continues to the main story, playing as the child instead of the father.
            {
                Console.WriteLine("You dismiss Sarah’s warning and in confusion, you decide to leave the cave with your son {0} and start a new life.", childName);
                Console.WriteLine("Far from magic, from the MAGISTERIUM.");
                Console.WriteLine("Years later, you live a normal life as a mechanic, repairing scraps people throw out.");
                Console.WriteLine("{0} lives his life trying to live a normal school life.", childName);
                Console.WriteLine("But something happens. Is it related to the warning Sarah carved down?");
                Console.WriteLine();
                Console.WriteLine("END OF PROLOGUE...");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Press any Key to continue to the Main Story...");
                Console.ReadKey();
                MainStory();
            }
            else
            {
                Console.WriteLine("That was not an option. Try again.");
            }

        }

        // Starts the alternate timeline where the father is imprisoned in the Panopticon after obeying Sarah's warning.
        static void AlternateStory()
        {
            Console.Clear();
            fatherHealth = 100; // Regained health
            fatherMana = 0;     // Magic sealed by Master Mo

            Console.WriteLine("                                     *****************************************");
            Console.WriteLine("                                     *              ALTERNATE STORY:         *");
            Console.WriteLine("                                     *         PANOPTICON IMPRISONMENT       *");
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("The years had turned you into a relic of the past...");
            Console.WriteLine("Deep beneath the Magisterium, your name survived only as a warning whispered among reckless apprentices.");
            Console.WriteLine("By now, your son would have been seventeen. A final-year mage. But you stole that future before he could even crawl.");
            Console.WriteLine("To the world, you were a monster. The man who murdered his own child.");
            Console.WriteLine("Perhaps you had saved everyone. Or perhaps that was only the excuse you clung to so the guilt would not destroy you.");
            Console.WriteLine();
            Console.WriteLine("Then one day, footsteps echoed through the abandoned tunnels...");
            Console.WriteLine("A cloaked figure emerged from the shadows, glowstones flickering around him.");
            Console.WriteLine("You could not see his face, but when he spoke your name, your blood ran cold.");
            Console.WriteLine("The voice was familiar.");
            Console.WriteLine();
            Console.WriteLine("What will you do?");
            Console.WriteLine("1. Ignore the familiar voice");
            Console.WriteLine("2. Raise your head and see who calls your name");
            Console.Write(">> ");

            int choice = ReadChoice(1, 2);
            if (choice == -1) return;
            Console.Clear();

            if (choice == 1)
            {
                Console.WriteLine("The voices of the past still haunted you...");
                Console.WriteLine("You tried to ignore it. But it refused to leave you alone.");
                Console.WriteLine("Slowly, you lifted your head, searching the corridor for whoever had called your name.");
            }
            else if (choice == 2)
            {
                Console.WriteLine("You raised your head to see who had called out to you so casually...");
                Console.WriteLine("The moment you saw that gut-wrenching smirk, all the color drained from your face.");
            }
            else
            {
                Console.WriteLine("The voice waits until you finally look up.");
            }

            Console.WriteLine();
            Console.WriteLine("It was Master Kat.");
            Console.WriteLine("One of the Magisterium’s lead mages — held in the same regard as Master Mo.");
            Console.WriteLine("And judging by the look on his face, he already knew far more than he should.");
            Console.WriteLine();
            Console.WriteLine("PRISON ESCAPE ARC. PRESS ANY KEY TO CONTINUE.");
            Console.ReadKey();
            Console.Clear();
            PrisonEscape();
        }

        // Presents Master Kat's prison escape offer and resolves the alternate story's second major choice.
        static void PrisonEscape()
        {
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine("                                     *              ALTERNATE STORY:         *");
            Console.WriteLine("                                     *               PRISON ESCAPE           *");
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("\"Hello, {0}.\"", fatherName);
            Console.WriteLine("Master Kat’s voice echoed through the stone chamber of the Panopticon.");
            Console.WriteLine("\"I would ask how the Panopticon has been treating you, but judging by the man sitting before me, I doubt the answer matters.\"");
            Console.WriteLine();
            Console.WriteLine("Master Kat looked older than you remembered, though his sharp eyes still carried the same unsettling calm.");
            Console.WriteLine("Ever since the Enemy of Death betrayed the Magisterium, something about Kat had changed.");
            Console.WriteLine("It was whispered among apprentices that Master Kat experimented with Chaos magic in secret...");
            Console.WriteLine();
            Console.WriteLine("\"Well, {0},\" he continued, stepping closer to your cell, ", fatherName);
            Console.WriteLine("\"are you going to sit there drowning in guilt, or are you coming with me? Even the Panopticon walls cannot hold someone forever.\"");
            Console.WriteLine("\"But I will leave the cuffs suppressing your mana, in case you decide to betray me.\"");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("CAUTION: THIS DECISION WILL AFFECT HOW THE GAME CONTINUES, YOUR SECOND TRIAL STARTS NOW.");
            Console.WriteLine();
            Console.WriteLine("What will you do?");
            Console.WriteLine("1. A man that can murder his own child deserves no freedom, spend the rest of your days paying for your sins.");
            Console.WriteLine("2. A chance to live, explore and possibly find the reason behind your previous action. Leave with Master Kat.");
            Console.Write(">> ");

            int choice = ReadChoice(1, 2);
            if (choice == -1) return;
            Console.Clear();

            if (choice == 1)
            {
                Console.WriteLine("You stare into Master Kat’s eyes.");
                Console.WriteLine("\"And why would I trust a traitor like you?\" you say coldly. \"Leave me here.\"");
                Console.WriteLine();
                Console.WriteLine("For the first time, disappointment crosses Kat’s face.");
                Console.WriteLine("Without another word, he turns and disappears into the shadows beyond the cell.");
                Console.WriteLine();
                Console.WriteLine("The years pass slowly beneath the Magisterium...");
                Console.WriteLine("Then one day, old and weakened, you hear footsteps outside your prison.");
                Console.WriteLine("Master Mo stands waiting.");
                Console.WriteLine("Without speaking, she unlocks the shackles around your wrists and ankles.");
                Console.WriteLine("Together, you walk through the silent tunnels and out beneath the open sky for the first time in decades.");
                Console.WriteLine("She leads you to a quiet cemetery overlooking the sea.");
                Console.WriteLine("Your wife’s grave rests beside your son’s. For a long time, you say nothing.");
                Console.WriteLine("But as the wind moves through the grass, a strange sense of peace settles over you at last.");
                Console.WriteLine();
                Console.WriteLine("END OF ALTERNATE STORY...");
                Console.WriteLine("Press any key to return to Main Menu.");
                Console.ReadKey();
                Console.Clear();
                ResetStats();
            }
            else if (choice == 2)
            {
                Console.WriteLine("Every instinct warned you not to trust Master Kat. But the Panopticon was a tomb, and too many questions still haunted your mind.");
                Console.WriteLine("\"I’m coming,\" you say quietly. Master Kat smiles faintly.");
                Console.WriteLine();
                Console.WriteLine("With a wave of his hand, keys lifted from a nearby guard post and flew into his palm.");
                Console.WriteLine("The cell door groaned open. He shattered the chains anchoring you to the wall, though the enchanted cuffs remained locked around your wrists and ankles.");
                Console.WriteLine("Almost immediately, alarm bells rang through the Panopticon. Guards flooded the corridor, summoning earth and fire magic.");
                Console.WriteLine("Kat summoned all 4 elements, demonstrating his title as 'Master'. The guards fell back in terror.");
                Console.WriteLine();
                Console.WriteLine("You chose a good day for this escape,\" you said loudly while running through the collapsing corridors.");
                Console.WriteLine("Master Kat replied, \"Master Mo is away at the Collegium.\"");
                Console.WriteLine();
                Console.WriteLine("The two of you emerged into the night air beyond the Magisterium grounds.");
                Console.WriteLine("Waiting in the forest were Chaos-ridden creatures — twisted elemental beasts you once would have destroyed without hesitation.");
                Console.WriteLine("Now they bowed their heads as Master Kat approached.");
                Console.WriteLine("Beyond them stood an enormous Air elemental, its body swirling with storm clouds and ash.");
                Console.WriteLine("\"Time for us to bid this place goodbye,\" Kat said.");
                Console.WriteLine("Then the creature spread its wings, and together you vanished into the darkness.");
                Console.WriteLine();
                Console.WriteLine("END OF ESCAPE ARC...");
                Console.WriteLine();
                Console.WriteLine("THE DARK HIDEOUT ARC. Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
                TheDarkHideout();
            }
        }

        // Continues the alternate story in the Enemy's hidden stronghold, then returns the player to the main menu.
        static void TheDarkHideout()
        {
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine("                                     *              ALTERNATE STORY:         *");
            Console.WriteLine("                                     *             THE DARK HIDEOUT          *");
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Master Kat and {0} arrive at the Enemy's stronghold in La Rinconada — ");
            Console.WriteLine("a cavernous mountain fortress, pulsing with chaos-ridden creatures and suffocating dark energy.", fatherName);
            Console.WriteLine();
            Console.WriteLine("{0} scowls, hatred etched across his face. \"Why are we here, Kat?\"", fatherName);
            Console.WriteLine("Master Kat's voice is calm, mocking. \"This is the Enemy's stronghold. ");
            Console.WriteLine("The Magistrium searched the world... yet it was always right beneath their noses.\"");
            Console.WriteLine();
            Console.WriteLine("Without warning, {0} lunges at him. Instantly, chaos-ridden creatures swarm, pinning him to the ground.", fatherName);
            Console.WriteLine("\"Don't be foolish,\" Master Kat sneers. \"These creatures will tear you apart before you touch me.\"");
            Console.WriteLine();
            Console.WriteLine("Breathing heavily, {0} relents. \"Are we here to face the Enemy of Death? You dragged me from the Panopticon for this?\"", fatherName);
            Console.WriteLine("Master Kat's tone shifts, almost mournful. \"Ah, Constantine Madden... my star pupil. My Master. The son I never had. He is dead, {0}.\"", fatherName);
            Console.WriteLine();
            Console.WriteLine("Rage flares in {0}'s eyes. \"Lies! He's been active for years — he killed Verity Torres, our last Makar, our only defense against him!\"", fatherName);
            Console.WriteLine("Master Kat smirks, his voice dripping with cruelty.");
            Console.WriteLine("\"That was not Constantine's doing. It was mine. Verity's head now serves as a door knob in one of my strongholds.\"");
            Console.WriteLine();
            Console.WriteLine("\"YOU MONSTER, I'LL—\" Chaos-ridden fists silence him, knocking him unconscious mid-roar.");
            Console.WriteLine("Master Kat chuckles, watching him collapse. ");
            Console.WriteLine("\"Such a chatterbox. But who can blame him? Twelve years without a soul to speak to... loneliness breeds madness.\"");
            Console.WriteLine();
            Console.WriteLine("The creatures drag {0} deeper into the fortress, swallowed by the shadows.", fatherName);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Press any key to return to Main Menu.");
            Console.ReadKey();
            Console.Clear();
            ResetStats();
            OpeningScreen();
        }

        // Begins the child's story years later and moves the player toward the Iron Trial evaluation.
        static void MainStory()
        {
            Console.Clear();
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine("                                     *                MAIN STORY:            *");
            Console.WriteLine("                                     *            CHILD OF MISCHIEF          *");
            Console.WriteLine("                                     *****************************************");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("In a North Carolina town, {0} Hunt was known for scowls, sarcasm, and trouble.", childName);
            Console.WriteLine("His injured leg made skateboarding harder, but it never stopped him from trying.");
            Console.WriteLine("The comic shop, arcade, video game store, and even the mayor all knew his name.");
            Console.WriteLine();
            Console.WriteLine("One day, {0} sneaked past the clerk at the local pet store to watch the animals,", childName);
            Console.WriteLine("He saw a naked mole that was about to be fed to a snake");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("What does {0} do in this situation?", childName);
            Console.WriteLine();
            Console.WriteLine("1. Free the naked mole.");
            Console.WriteLine("2. Ignore it, it's the way life is.");
            Console.WriteLine("3. Why only free the mole, that seems unfair.");
            Console.WriteLine();
            Console.Write(">> ");

            int choice = ReadChoice(1, 3);
            if (choice == -1) return;
            Console.Clear();

            if (choice == 1)
            {
                Console.WriteLine("{0} rescued the mole, bolted into the May Day Parade, and lost track of it.", childName);
                Console.WriteLine("The mayor screamed when the mole landed in his lap. The clerk caught {0} laughing.", childName);
                Console.WriteLine("{0} apologized, then made {1} give the mole back.", fatherName, childName);
                Console.WriteLine("{0}’s father didn’t approve of stealing. As far as he was concerned, it was almost as bad as magic.", childName);
            }
            else if (choice == 2)
            {
                Console.WriteLine("{0} knew what was going to happen to the mole rat, but decided to ignore it.", childName);
                Console.WriteLine("He thought of the consequences he might have to deal with if his father found out.");
                Console.WriteLine("Plus, he would be depriving the snake its only meal");
                Console.WriteLine("Afterwards, he went skating to the May Day Parade");
            }
            else if (choice == 3)
            {
                Console.WriteLine("{0} freed the mole and every mouse meant for the snake's dinner.", childName);
                Console.WriteLine("The parade dissolved into shrieks, scattering feet, and one furious mayor.");
                Console.WriteLine("{0} apologized, then made {1} return the animals.", fatherName, childName);
                Console.WriteLine("{0}’s father didn’t approve of stealing. As far as he was concerned, it was almost as bad as magic.", childName);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }

            Console.WriteLine();
            Console.WriteLine("It's a new day, and {0} goes out to practice skateboarding.", childName);
            Console.WriteLine("Suddenly, high school bullies appear. Taller, quicker, and more dangerous.");
            Console.WriteLine("{0} thinks of his number one rule to avoid being bullied, ", childName);
            Console.WriteLine("take down the toughest guy in the yard and the rest will flee.");
            Console.WriteLine();
            Console.WriteLine("What does {0} do?", childName);
            Console.WriteLine("1. Avoid conflict and run.");
            Console.WriteLine("2. Show them you are not the one.");
            Console.WriteLine();
            Console.Write(">> ");

            int option = ReadChoice(1, 2);
            if (option == -1) return;
            Console.Clear();

            if (option == 1)
            {
                Console.WriteLine(" {0} acknowledges being outmatched and tries to flee.", childName);
                Console.WriteLine("But the damaged leg slows him down... all that surgery and therapy wasted.");
            }
            else if (option == 2)
            {
                Console.WriteLine("{0} decides to fight back.", childName);
                Console.WriteLine("He punches the toughest-looking bully, but these weren’t his usual school bullies...");
            }
            else
            {
                Console.WriteLine("Invalid choice. The bullies close in regardless...");
            }

            Console.WriteLine();
            Console.WriteLine("They catch him, beat him down, and demand an apology.");
            Console.WriteLine("\"Sorry for being awesome, losers,\" he muttered before blacking out.");
            Console.WriteLine("When {0} opens his eyes, the bullies are running from a crack split through the playground.", childName);
            Console.WriteLine("The fissure runs from the swings to the shed, as if a small earthquake started under him.");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Press enter to continue story...");
            Console.ReadKey();

            Console.Clear();
            Console.WriteLine("\"Father, something happened... the ground split beneath me!\" said {0}", childName);
            Console.WriteLine("{0}'s face went pale. It was time to tell the truth.", fatherName);
            Console.WriteLine("\"That was no accident. It’s time you knew the truth.\"");
            Console.WriteLine("\"Magic runs in families. Not all inherit it... but you might. I am so sorry, {0}\". {1} looked haunted by his own words.", childName, fatherName);
            Console.WriteLine();
            Console.WriteLine("\"So... I caused the split? Is that what mages do?\" {0} asked.", childName);
            Console.WriteLine("\"Mages draw on the five elements — earth, water, fire, air, and the most dangerous of all... chaos, the void.\" {0} replied", fatherName);
            Console.WriteLine("\"At first, magic is overwhelming. Young mages have little control. You must resist it, {0}. Never use it again... or the Magisterium will take you.\"", childName);
            Console.WriteLine();
            Console.WriteLine("\"The Magisterium?\" {0} asked.", childName);
            Console.WriteLine("\"An underground maze buried deep. Many who enter never return,\" said {0}.", fatherName);
            Console.WriteLine("\"But... you’re a mage too, aren’t you?\" {0} asked.", childName);
            Console.WriteLine("\"I haven’t touched magic since your mother died.\"");
            Console.WriteLine("\"Did she also go to the tunnels?\"");
            Console.WriteLine("\"She did, and magic was what killed her. That is why you must never draw their attention.\"");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Press enter to continue story...");
            Console.ReadKey();

            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("Nightmares followed {0} until the magic evaluation finally arrived.", childName);
            Console.WriteLine("{0} pulled him from school and drove him toward the Iron Trial in a silver 1937 Rolls-Royce Phantom.", fatherName);
            Console.WriteLine("{0} spotted Kylie Myles leaving too. Was she being tested?", childName);
            Console.WriteLine("Before he could warn her, {0} blocked his view.", fatherName);
            Console.WriteLine("\"We must leave now,\" {0} said firmly.", fatherName);
            Console.WriteLine("Inside the car, {0} spotted his old crutches tossed in the backseat.", childName);
            Console.WriteLine("\"What are those for? I haven’t used them in years,\" he asked.");
            Console.WriteLine("\"They’re to make you look unfit for the test,\" {0} replied. \"Remember, the plan is for you to fail.\"", fatherName);
            Console.WriteLine("\"That seems like cheating,\" {0} objected.", childName);
            Console.WriteLine("\"{0}, people cheat to win. You can’t cheat to lose,\" {1} answered coldly.", childName, fatherName);
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("What will you do?");
            Console.WriteLine("1. Confront your father about his plan.");
            Console.WriteLine("2. Stay silent and obey.");
            Console.WriteLine("3. Try to warn Kylie anyway.");
            Console.Write(">> ");

            int choose = ReadChoice(1, 3);
            if (choose == -1) return;
            Console.Clear();

            if (choose == 1)
            {
                Console.WriteLine("\"Can't I at least give the test a fair shot?\" {0} asked.", childName);
                Console.WriteLine("{0} frowns as he enters the driver seat, gripping the wheel tighter. \"You don’t understand the danger, but you will.\"", fatherName);
            }
            else if (choose == 2)
            {
                Console.WriteLine("{0} stays quiet, staring out the window as the Rolls-Royce rumbles forward.", childName);
                Console.WriteLine("Inside, doubt gnaws at him, but he lets his father believe what he wants.");
            }
            else if (choose == 3)
            {
                Console.WriteLine("\"Kylie needs to be warned, she might not know what she's up against.\" {0} said.", childName);
                Console.WriteLine("\"Forget her, {0}. Focus on failing the test.\" {1} replied.", childName, fatherName);
            }

            else
            {
                Console.WriteLine("Invalid choice. The car drives on, carrying you toward the Iron Trial...");
            }

            Console.WriteLine("The car crossed into Virginia, and {0}'s warning repeated in {1}'s head: stay blank, think of anything else, fail the test.", fatherName, childName);
            Console.WriteLine();
            Console.WriteLine("Mini-Game: Empty Your Mind");
            Console.WriteLine("What does {0} focus on to avoid thinking about magic?", childName);
            Console.WriteLine("1. Skateboard tricks.");
            Console.WriteLine("2. The crack in the playground.");
            Console.WriteLine("3. The Magisterium tunnels.");
            Console.Write(">> ");

            int focusChoice = ReadChoice(1, 3);
            if (focusChoice == -1) return;
            Console.Clear();

            if (focusChoice == 1)
            {
                Console.WriteLine("{0} counts imaginary skateboard tricks until his thoughts almost settle.", childName);
            }
            else if (focusChoice == 2)
            {
                Console.WriteLine("The playground crack flashes in {0}'s mind, making the magic feel closer.", childName);
            }
            else if (focusChoice == 3)
            {
                Console.WriteLine("The thought of tunnels makes {0}'s fear sharper, but at least he knows what he is afraid of.", childName);
            }
            Console.WriteLine();
            Console.WriteLine("The Rolls-Royce swung off the highway onto a narrow dirt road.");
            Console.WriteLine("The sign ahead read: \'AIRFIELD CLOSED FOR RENOVATION\'.");
            Console.WriteLine("The car jolted violently, not built for rough paths.");
            Console.WriteLine("{0} gripped the door frame to keep from hitting his head.", childName);
            Console.WriteLine();
            Console.WriteLine("The trees parted around a massive steel hangar surrounded by cars and nervous families.");
            Console.WriteLine();
            Console.WriteLine("\"We’re late,\" {0} whispered.", childName);
            Console.WriteLine("{0} gave a grim smile. \"Good.\"", fatherName);
            Console.WriteLine();
            Console.WriteLine("Inside, kids crowded the hangar while blue tape marked symbols across the concrete.");
            Console.WriteLine("At the far end stood the mages: silent, watchful, and waiting.");
            Console.WriteLine();
            Console.WriteLine("THE IRON TRIAL ARC. Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            MagisteriumIntroduction();
        }

        // Introduces the Magisterium mages, the Trial setting, and the rules before the tests begin.
        static void MagisteriumIntroduction()
        {
            Console.WriteLine("{0} always wondered how mages looked like.", childName);
            Console.WriteLine("His father looked normal, but he expected the others to be wearing pointy hats and robes.");
            Console.WriteLine("But to {0}'s disappointment, they all looked normal. Unlike in the movies.", childName);
            Console.WriteLine();
            Console.WriteLine("There were six mages on the stage. The tallest stepped forward and addressed the families in the bleachers.");
            Console.WriteLine("\"Welcome, aspirants, and welcome, families of aspirants, to the most significant afternoon of your child’s life.\" ");
            Console.WriteLine("\"Do they all know they’re here to try to get into magic school?\" {0} asked quietly.", childName);
            Console.WriteLine("His father shook his head. \"The parents believe whatever delusions they want to believe\"");
            Console.WriteLine();
            Console.WriteLine("The mage went on, explaining how the afternoon was going to go, how long it would take.");
            Console.WriteLine("{0} could hear him, but he heard another voice, too, one that seemed to come from everywhere and nowhere at once.", childName);
            Console.WriteLine("\'When Master Brent finishes speaking, all aspirants should rise and come to the front. The Trial is about to begin.\'");
            Console.WriteLine("\"Did you hear that?\" {0} asked his dad, who nodded. \"Can the other kids hear the voice too?\"", childName);
            Console.WriteLine("\"Anyone who had any magical occurrence before can hear Master Todd.\" Said {0}.", fatherName);
            Console.WriteLine("\"Some aspirants have already guessed what they are, some already know for sure, and the rest are about to find out.\"");
            Console.WriteLine("As {0} was about to head down the bleachers, {1} grabbed him \"Just remember what I said and it will all be over soon. Now go.\"", childName, fatherName);
            Console.WriteLine("As {0} made his way down the bleachers, the other kids were being corralled into groups", childName);
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            TheWhiteRoom();
        }

        // Sets up the first test room, introduces key aspirants, and explains how the Trial works.
        static void TheWhiteRoom()
        {
            Console.WriteLine("A young mage with dreadlocks stood in front of {0}'s group.", childName);
            Console.WriteLine("\"I am Master Lathitha. And for the first test, you all be together. Follow me to the white room.\"");
            Console.WriteLine("{0} was at the back walking slow. He knew this would make it seem like he didn't care for the test.", childName);
            Console.WriteLine("Which would be an advantage according to his father's plan. But he hated the stares he used to get from that.");
            Console.WriteLine("So he hurried ahead, accidentally banged into the shoulders of a pretty girl with large dark eyes.");
            Console.WriteLine("She shot him an annoyed look from underneath the even darker curtain of her hair.");
            Console.WriteLine("\"Sorry,\" {0} said automatically.", childName);
            Console.WriteLine("\"We're all nervous\" the girl said, which was funny, because she didn’t look nervous.");
            Console.WriteLine("She looked composed, there wasn't a speck of dust on her expensive looking outfit.");
            Console.WriteLine("You would think she comes from a royal lineage. A princess maybe.");
            Console.WriteLine("\"You're Tamara!\" a tall Asian boy said as she moved away from {0}.", childName);
            Console.WriteLine();
            Console.WriteLine("{0} started feeling self-conscious, like everyone saw only his limp.", childName);
            Console.WriteLine("He reminded himself that as soon as he failed the exams, he’d never have to see any of these people again.");
            Console.WriteLine("Also, they were going to die underground.");
            Console.WriteLine();
            Console.WriteLine("After an endless series of halls, they reached the white room, where desks stood in neat rows.");
            Console.WriteLine("The room looked like a standard exam room, each table was designated to a specific aspirant.");
            Console.WriteLine("{0} found his in the third row and slid into the seat, behind a kid with pale wavy hair and a soccer team jacket.", childName);
            Console.WriteLine("The boy smiled at {0} as though he was genuinely happy to be seated near him.", childName);
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("{0} was expecting the tests to be scary, but the only danger was him being bored to death.", childName);
            Console.WriteLine("\"First of all, I want to welcome you all to the Iron Trial,\" Master Lathitha went on, clearing her throat.");
            Console.WriteLine("She had the same sense of awkward nervousness, as if she wasn’t used to spending a lot of time around kids.");
            Console.WriteLine("\"Now that we’re away from your guardians, we can explain in more detail what is going to happen today.");
            Console.WriteLine("Some of you may have got an invitation to apply for music school, or a school that concentrates on astronomy or advanced mathematics, etc");
            Console.WriteLine("But you are actually here to be evaluated for acceptance into the Magisterium.\"");
            Console.WriteLine("She raised her hands, the classroom dissolved into a glittering cavern, its floor now mica-flecked stone and its ceiling hung with shimmering stalactites.");
            Console.WriteLine("The children sat at their desks, surrounded by the sudden transformation of walls into rough-hewn rock.");
            Console.WriteLine("In that moment, despite everything his father had told Call, he wanted to go to the Magisterium");
            Console.WriteLine("It no longer seemed dark or scary, but amazing. But in that moment, he thought of his father's words:");
            Console.WriteLine("The magicians will tempt you with pretty illusions and elaborate lies. Don’t be drawn in.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Master Lathitha went on, her voice gaining in confidence. \"Some of you are legacy students, while others are believed to have the potential to become mages");
            Console.WriteLine("But none of you are assured a place. Only the Masters know what makes a perfect candidate.\"");
            Console.WriteLine("{0} stuck his hand up and, without waiting to be called on, asked, \"What if you don’t want to go?\"", childName);
            Console.WriteLine("\"Why wouldn't anyone want to go to pony school?\" wondered a small, pale boy with brown hair, scrawny long legs and arms ");
            Console.WriteLine("sticking out of a blue T-shirt with a faded picture of a horse on it.");
            Console.WriteLine("Master Lathitha looked annoyed. \"Drew Wallace, this is not a pony school. If you possess enough magic, attendance is not optional. You will be ");
            Console.WriteLine("tested to see if you possess the qualities that will lead you to be chosen as an apprentice, and to accompany your teacher, called your Master, to the Magisterium.");
            Console.WriteLine("The trial is for your safety and everyone surrounding you.\"");
            Console.WriteLine("\"So what happens if you don’t get into the Magisterium?\" asked the girl with the braids.");
            Console.WriteLine("\"Good question, Gwenda Mason,\" said Master Lathitha. \"To be a successful mage, you need three things: ");
            Console.WriteLine("Sufficient amount of magic, which you all have to some degree. The knowledge how use the surrounding mana, which we can give to you. And control of your magic, ");
            Console.WriteLine("which must come from within you. Now as untrained mages, if you possess neither an aptitude for learning nor for control, then you will not find a place at the Magisterium");
            Console.WriteLine("In that case, we will make sure that you — and your families — are permanently safe from magic or any danger of succumbing to the elements.\"");
            Console.WriteLine("Succumbing to the elements? What does that mean? {0} wondered.", childName);
            Console.WriteLine("The images of the cavern slowly faded away. They were in the same white room they’d always been in.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            TheFirstTrial();

        }

        // Runs the written-test scene and pen-shaking mini-game that leads into the gymnasium test.
        static void TheFirstTrial()
        {
            Console.WriteLine("\"The pens in front of you are special\" she said, nervously. {0} wondered how old she was. She seemed young, maybe a few years older than him.");
            Console.WriteLine("She had to be an accomplished magician to be a Master.");
            Console.WriteLine("\"You may begin reviewing the questions.\" {0} opens the book, squinting at the first question: ", childName);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("     1. A dragon and a wyvern set out at 2 P.M. from the same cavern, headed in the same direction.");
            Console.WriteLine("        The average speed of the dragon is 30 mph slower than twice the speed of the wyvern. ");
            Console.WriteLine("        In 2 hours,the dragon is 20 miles ahead of the wyvern. Find the flight speed of the dragon, ");
            Console.WriteLine("        factoring in that the wyvern is bent on revenge.");
            Console.WriteLine();
            Console.WriteLine("Revenge? {0} goggled at the page, then flipped it. The next one was no better.", childName);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("     2. Lucretia is preparing to plant a crop of deadly nightshade this autumn. She will plant 4 patches ");
            Console.WriteLine("        of common nightshade with 15 plants in each patch. She estimates that 20 percent of the field will be");
            Console.WriteLine("        planted with a test crop of woody nightshade. How many nightshade plants are there in all?");
            Console.WriteLine("        If Lucretia is an earth mage who has crossed three of the gates, ");
            Console.WriteLine("        how many people can she poison with the deadly nightshade before she is caught and beheaded?");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("{0} blinked at the test, should he try to answer or sabotage the test?", childName);
            Console.WriteLine("\"Shake the pen to activate the ink. Show your work. The Trial begins now.\"");
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Mini-Game: Shake the pen until it activates.");
            Console.WriteLine("Press ENTER repeatedly to shake the pen. Shake 5 times to succeed!");
            Console.WriteLine();

            int shakes = 0;
            while (shakes < 5)
            {
                Console.ReadLine();
                shakes++;
                Console.WriteLine($"Shake count: {shakes}");
            }

            Console.WriteLine();
            Console.WriteLine("Suddenly, the pen explodes with ink!");
            Console.WriteLine("Blue ink sprays everywhere — across your desk, your hair, and even onto the blond boy in front of you.");
            Console.WriteLine("The class gasps. Master Lathitha stares in shock.");
            Console.WriteLine("\"{0}, please leave the room and clean yourself up,\" she orders.", childName);

            Console.WriteLine("You stagger out, covered in ink. The other kids whisper: 'The freak with the ink...'");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            TheGymnasium();
        }

        // Moves the player's group to the gymnasium and introduces Master Smitt's rope-ladder challenge.
        static void TheGymnasium()
        {
            Console.WriteLine("After trying to remove as much ink as you could, you bump into a black haired boy. Same one who was with Tamara.");
            Console.WriteLine("\"Nice look with the shirt, For your sake, I hope the next test doesn’t involve explosions. Or, oh, wait — I hope it does.\"");
            Console.WriteLine("\"Shut up\" {0} muttered, aware that this was hardly the greatest comeback of all time.", childName);
            Console.WriteLine("He slouched against the wall until Master Lathitha called them all to order.");
            Console.WriteLine("Silence fell as she called out names in groups of five, directing each group down a corridor and telling them to wait at the other end");
            Console.WriteLine();

            Console.WriteLine("\"{0} Hunt!\" she called out, and {0} shuffled along to join his group, which also contained, to his dismay,", childName);
            Console.WriteLine("the black-haired boy, whose name turned out to be Jasper deWinter, and the blond boy he’d spattered ink on earlier, who was Aaron Stewart.");
            Console.WriteLine("The other two kids in {0}’s new group were Kylie Myles and a nervous-looking girl named Celia", childName);
            Console.WriteLine("\"Hey, Kylie,\" {0} said, thinking now is the perfect time to tell her about the dangers of the Magisterium.", childName);
            Console.WriteLine("She looked apologetic. \"Would you mind … not talking to me?\"");
            Console.WriteLine("\"What?\" They had started moving off down the hall, and {0} limped faster to keep up. \"Seriously?\"", childName);
            Console.WriteLine("She shrugged. \"You know how it is. I’m trying to make a good impression, and talking to you isn’t going to help. Sorry!\"");
            Console.WriteLine("\"I hope the eyeless fish eat you!\" he called after her as she skipped ahead, catching up with Jasper and Aaron.");
            Console.WriteLine();
            Console.WriteLine("Master Lathitha led them around a last corner, into a huge room that was set up like a gymnasium.");
            Console.WriteLine("There was a high ceiling, and from the center of it dangled a big red ball, suspended high over their heads.");
            Console.WriteLine("Next to the ball was a long rope ladder with wooden rungs that reached from the roof to brush the floor.");
            Console.WriteLine("This was ridiculous. He couldn’t climb with his leg the way it was. He was supposed to be throwing these tests on purpose, ");
            Console.WriteLine("not being so terrible at them that he’d never have been able to get into magic school in the first place. ");
            Console.WriteLine();
            Console.WriteLine("\"I will now leave you to Master Smitt,\" Master Lathitha said to {0}'s group, indicating a tall athletic man.", childName);
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            TheSecondTrial();
        }

        // Runs the rope-ladder trial and triggers the uncontrolled fire incident regardless of player approach.
        static void TheSecondTrial()
        {
            Console.WriteLine("\"This test is deceptively simple,\" said Master Smitt, attempting to look menacing. \"Climb the rope ladder and get the ball. Who would like to go first?\"");
            Console.WriteLine("As several kids shot up their hands, Master Smitt pointed to Jasper.");
            Console.WriteLine("Jasper tries first, but the ladder stretches endlessly. He falls in frustration.");
            Console.WriteLine("\"Very good,\" said Master Smitt. \"Who would like to go next?\"");
            Console.WriteLine("\"Let me try it again, I know I can do it now.\"said Jasper, a whine creeping into his voice.");
            Console.WriteLine("\"You will get another chance once all the aspirants have taken their turns\"");
            Console.WriteLine("As Jasper goes back to the group, others attempted but did no better. Celia got the farthest before losing her grip and falling onto a practice mat.");
            Console.WriteLine("Her flower hair clip wound up a little mangled. Although she didn’t want to show she was upset, ");
            Console.WriteLine("{0} could tell she was by the way she kept anxiously trying to fix the clip back into place.", childName);
            Console.WriteLine();
            Console.WriteLine("Aaron climbs next, moving fluidly, and knocks the ball free with ease. The crowd applauds.");
            Console.WriteLine("\"Very good,\" Master Smitt said, using exactly the same words and tone he’d used with everyone else.");
            Console.WriteLine("\"{0} Hunt,\" the mage said next. {0} stepped forward, wishing that he’d thought to bring a doctor’s note. \"I can’t.\"", childName);
            Console.WriteLine("Master Smitt looked him over. \"Why not?\" \"My leg. I’m not supposed to do gym stuff\" said {0}", childName);
            Console.WriteLine("The mage shrugged. \"So don’t.\"");
            Console.WriteLine("{0} fought down a blaze of anger. \"It's not an excuse. My leg bones were shattered when I was a baby.", childName);
            Console.WriteLine("I’ve had ten operations, and as a result, I’ve got sixty iron screws in there holding my leg together. Do you need to see the scars?");
            Console.WriteLine("He hoped Master Smitt would say no. His left leg was a mass of red incision lines and ugly bunched tissue. He wouldn't show it to anyone.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("\"These tests aren’t all obvious,\" Master Smitt said. \"At least try, {0}. If you fail, we move on to the next one.\"", childName);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Mini-Game: Attempt to climb the rope.");
            Console.WriteLine();
            Console.WriteLine("Choose your action:");
            Console.WriteLine("1. Try to climb despite your injured leg.");
            Console.WriteLine("2. Refuse to take the test.");
            Console.WriteLine("3. Focus your anger on the ball.");
            Console.Write(">> ");

            int choice = ReadChoice(1, 3);
            if (choice == -1) return;

            if (choice == 1)
            {
                Console.WriteLine("{0} grips the rope and places weight on his injured leg. Pain shoots through him.", childName);
                Console.WriteLine("He falls immediately, Jasper laughs cruelly.");
                Console.WriteLine("The embarrassment of seeing the other kids laugh made {0} furious. Then out of nowhere...", childName);
                PlaySoundEffect(SOUND_DANGER);
                Console.WriteLine("BOOM! The ball bursts into flames, showering molten plastic across the gym!");
                Console.WriteLine("Smoke fills the air. Kids scream. Master Rockmaple roars: 'GET OUT!' as chaos erupts.");
            }
            else if (choice == 2)
            {
                Console.WriteLine("He glares at Master Smitt. \"I won't be taking this test.\"");
                Console.WriteLine("The mage shrugs. \"Okay, then.\" The other kids whisper, some pitying, others annoyed.");
                Console.WriteLine("{0} felt as if Master Smitt was mocking him. The embarrassment only fueled his anger.", childName);
                PlaySoundEffect(SOUND_DANGER);
                Console.WriteLine("Suddenly — BOOM! The ball bursts into flames, showering molten plastic across the gym!");
                Console.WriteLine("Smoke fills the air. Kids scream. Master Rockmaple roars: 'GET OUT!' as chaos erupts.");
            }
            else if (choice == 3)
            {
                Console.WriteLine("You stare furiously at the ball, hatred boiling inside you.");
                PlaySoundEffect(SOUND_DANGER);
                Console.WriteLine("Suddenly — BOOM! The ball bursts into flames, showering molten plastic across the gym!");
                Console.WriteLine("Smoke fills the air. Kids scream. Master Rockmaple roars: 'GET OUT!' as chaos erupts.");
            }

            Console.WriteLine();
            Console.WriteLine("“But my turn!” Jasper protested. “How am I going to get my second turn now that the freak has totally destroyed the ball?");
            Console.WriteLine("\"I SAID GET OUT\" Master Smitt lashed at Jasper.");
            Console.WriteLine("{0} bringing up the rear, intensely conscious of the fact that both Jasper and Master Smitt were glaring at him with hatred.", childName);
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            TheThirdTrial();

        }

        // Runs the paper-control trial where the player accidentally fuses the paper into the desk.
        static void TheThirdTrial()
        {
            Console.WriteLine("Master Rockmaple marched angrily, leading the group away from the gymnasium.");
            Console.WriteLine("Everyone was moving so fast that there was no way for {0} to keep up.", childName);
            Console.WriteLine("His leg hurt more than ever and he smelled like a burning tire factory.");
            Console.WriteLine("He limped behind the others, wondering if anyone had ever messed up this badly in the history of the Magisterium.");
            Console.WriteLine();
            Console.WriteLine("\"You okay?\" Aaron asked, dropping back so he could walk alongside {0}.", childName);
            Console.WriteLine("\"Fine,\" {0} said, gritting his teeth. \"Never better.\"", childName);
            Console.WriteLine("\"I have no idea how you did what you did, but that was epic,\" Aaron said.");
            Console.WriteLine("{0} started to laugh, then stopped himself. He did not want to like any of the other kids.", childName);
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("They entered another boring industrial room, with rows of desks and one sheet of paper resting on each desk.");
            Console.WriteLine("\"This is a test of your ability to control your magic,\" Master Rockmaple said.");
            Console.WriteLine("\"You will be using the element of air. Concentrate on the paper in front of you until you lift it off the desk.\"");
            Console.WriteLine("\"Lift it straight up, without allowing it to wobble or fall.\"");
            Console.WriteLine();
            Console.WriteLine("Relief washed through {0}. All he had to do was make sure the paper did not fly into the air.", childName);
            Console.WriteLine("His whole life, he had managed not to make pieces of paper fly around classrooms.");
            Console.WriteLine();
            Console.WriteLine("Aaron's paper rose into the air, perfectly level. He grinned and joined Master Rockmaple at the front.");
            Console.WriteLine("Jasper pricked his finger with a sewing pin, then slumped back as his paper folded itself into an airplane.");
            Console.WriteLine("The airplane zoomed across the room and hit {0} directly in the forehead.", childName);
            Console.WriteLine();
            Console.WriteLine("\"Jasper, that is enough,\" Master Rockmaple said. \"Get up here.\"");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Mini-Game: The Paper Test");
            Console.WriteLine();
            Console.WriteLine("The paper sits in front of you. What should {0} do?", childName);
            Console.WriteLine("1. Concentrate on keeping the paper completely still.");
            Console.WriteLine("2. Try to lift it carefully like Master Rockmaple asked.");
            Console.WriteLine("3. Give up and tell Master Rockmaple you cannot do it.");
            Console.Write(">> ");

            int choice = ReadChoice(1, 3);
            if (choice == -1) return;
            Console.Clear();

            if (choice == 1)
            {
                Console.WriteLine("{0} glared at the paper and pictured himself holding it down against the desk.", childName);
                Console.WriteLine("\"Stay put,\" he thought savagely. \"Don't you move.\"");
                Console.WriteLine("The paper did not flutter. It did something much worse.");
            }
            else if (choice == 2)
            {
                Console.WriteLine("{0} tried to lift the paper, but panic made his thoughts twist in the wrong direction.", childName);
                Console.WriteLine("Instead of rising, the paper pressed harder and harder into the wood.");
            }
            else if (choice == 3)
            {
                Console.WriteLine("{0} sat back. \"I can't do it,\" he said.", childName);
                Console.WriteLine("He reached for the paper, relieved the test was over, but his fingers could not grip the edge.");
            }
            Console.WriteLine();
            Console.WriteLine("Somehow, the paper had sunk into the wood of the desk.");
            Console.WriteLine("\"Master Rockmaple, there is something wrong with my paper,\" {0} said.", childName);
            Console.WriteLine("\"Everyone under the desks!\" Jasper shouted, but nobody listened.");
            Console.WriteLine("Master Rockmaple stalked over and stared down at the paper, now fused completely to the desk.");
            Console.WriteLine("\"Who did this?\" he demanded. \"Is this someone's idea of a prank?\"");
            Console.WriteLine();
            Console.WriteLine("{0} wanted to say he had only been trying to keep it from moving, but the words would not come.", childName);
            Console.WriteLine("\"Maybe the paper is defective,\" he said.");
            Console.WriteLine("\"It is just paper!\" Master Rockmaple shouted.");
            Console.WriteLine();
            Console.WriteLine("\"Fine. You get a zero. No, wait. You get minus ten.\"");
            Console.WriteLine("\"I think we can all be grateful that the final test is one you do alone.\"");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue to the final test...");
            Console.ReadKey();
            Console.Clear();
            TheFourthTrial();
        }

        // Runs Master Mo's flame test and sets up the final apprentice selection scene.
        static void TheFourthTrial()
        {
            Console.WriteLine("The aspirants stood in the hallway outside a double door, waiting to be called inside.");
            Console.WriteLine("Jasper spoke to Aaron while looking over at {0}, like {0} was the subject they were discussing.", childName);
            Console.WriteLine("{0} sighed. This was the last test. Soon he would be heading home with his dad.", childName);
            Console.WriteLine();
            Console.WriteLine("\"{0} Hunt,\" called a mage with a snake-shaped necklace. \"Master Mo is waiting for you inside.\"", childName);
            Console.WriteLine();
            Console.WriteLine("Press any key to enter...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("The room was large, empty, and dim, with a wooden floor.");
            Console.WriteLine("A single mage sat beside a large wooden bowl filled with water.");
            Console.WriteLine("At the center of the water burned a flame without wick or candle.");
            Console.WriteLine();
            Console.WriteLine("Master Mo was a large, dark-skinned man with a bald head and a low, rumbling voice.");
            Console.WriteLine("\"Take the bowl,\" he said.");
            Console.WriteLine("\"But the flame will go out,\" {0} protested.", childName);
            Console.WriteLine("\"That is the test,\" said Mo. \"See if you can keep the flame burning, and for how long.\"");
            Console.WriteLine();
            Console.WriteLine("There was something about Master Mo that made {0} want to do better.", childName);
            Console.WriteLine("But that did not matter. There was no way he was going to the Magisterium.");
            Console.WriteLine();
            Console.WriteLine("Mini-Game: The Flame Test");
            Console.WriteLine();
            Console.WriteLine("What does {0} do with the bowl?", childName);
            Console.WriteLine("1. Hold it steady and let the flame burn.");
            Console.WriteLine("2. Tilt the bowl to slosh water over the flame.");
            Console.WriteLine("3. Shake the bowl until the flame sputters.");
            Console.Write(">> ");

            int choice = ReadChoice(1, 3);
            if (choice == -1) return;
            Console.Clear();

            if (choice == 1)
            {
                Console.WriteLine("{0} held the bowl steady. The flame leaped higher, bright and hungry.", childName);
                Console.WriteLine("For one dangerous second, he forgot he was supposed to fail.");
            }
            else if (choice == 2)
            {
                Console.WriteLine("{0} tilted the bowl, trying to drown the flame.", childName);
                Console.WriteLine("The fire burned through the water as if the water was only air.");
            }
            else if (choice == 3)
            {
                Console.WriteLine("{0} shook the bowl, sending small waves over the fire.", childName);
                Console.WriteLine("The flame sputtered, but it refused to die.");
            }
            Console.WriteLine();
            Console.WriteLine("\"{0} Hunt,\" Master Mo said. \"I am surprised at you.\"", childName);
            Console.WriteLine("He told {0} that he had taught both of his parents at the Magisterium.", childName);
            Console.WriteLine("They had been his apprentices, top of their class, with the best marks in the Trial.");
            Console.WriteLine("Then he said {0}'s mother would have been disappointed to see him trying to fail.", childName);
            Console.WriteLine();
            Console.WriteLine("At the mention of his mother, the wooden bowl cracked into splintered pieces.");
            Console.WriteLine("Each shard caught fire and burned steadily at {0}'s feet.", childName);
            Console.WriteLine("The flames shot along the spilled water like it was gasoline.");
            Console.WriteLine();
            Console.WriteLine("\"Stop it! Stop it right now!\" Master Mo shouted, grabbing {0}'s hands and slamming them together.", childName);
            Console.WriteLine("Abruptly, all the fires went out.");
            Console.WriteLine();
            Console.WriteLine("\"I didn't mean to do that,\" {0} said. \"I don't even know what happened.\"", childName);
            Console.WriteLine("\"What happened is that you failed another test,\" said Master Mo.");
            Console.WriteLine("\"You may go back out and join your father on the bleachers to await your final score.\"");
            Console.WriteLine();
            Console.WriteLine("Press any key to see the trial results...");
            Console.ReadKey();
            Console.Clear();
            TrialResults();
        }

        // Shows the Trial results, Master Mo's final choice, and the ending of the Iron Trial arc.
        static void TrialResults()
        {
            Console.WriteLine("{0} slipped back into the hangar covered in blood, ink, and burned plastic smell.", childName);
            Console.WriteLine("The scoreboards showed Aaron and Tamara at the top, Jasper close behind, and {0} dead last.", childName);
            Console.WriteLine("His father looked almost pleased.");
            Console.WriteLine();
            Console.WriteLine("\"{0}!\" {1} said, jumping to his feet. \"What happened?\"", childName, fatherName);
            Console.WriteLine("\"I messed up,\" {0} said. \"I think I really messed up.\"", childName);
            Console.WriteLine("\"It is okay. You were supposed to mess up.\"");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Master Mo strode out, and the whole crowd fell silent.");
            Console.WriteLine("He explained that each Master would choose apprentices for five years at the Magisterium.");
            Console.WriteLine();
            Console.WriteLine("{0}'s father gripped his shoulder. \"You won't get picked,\" he whispered.", childName);
            Console.WriteLine();
            Console.WriteLine("\"Let the selection process begin!\" Master Mo boomed.");
            Console.WriteLine("Aaron Stewart and Tamara Rajavi were called first.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Master Mo's dark eyes swept over the room one more time.");
            Console.WriteLine("Jasper was already half out of his seat, certain his name would be called.");
            Console.WriteLine();
            TypewriterLine($"\"{childName} Hunt!\" Master Mo said, announcing his final apprentice.", ConsoleColor.Yellow, 55);
            Console.WriteLine();
            Console.WriteLine("The bottom fell out of {0}'s world.", childName);
            Console.WriteLine("There were surprised gasps as everyone scanned the whiteboards and found his name at the very bottom.");
            Console.WriteLine("\"{0} Hunt, please come down here,\" Master Mo repeated.", childName);
            Console.WriteLine();
            Console.WriteLine("What does {0} do?", childName);
            Console.WriteLine("1. Go to Master Mo.");
            Console.WriteLine("2. Stay with your father.");
            Console.Write(">> ");

            int choice = ReadChoice(1, 2);
            if (choice == -1) return;
            Console.Clear();

            if (choice == 1)
            {
                Console.WriteLine("{0} started to stand, but {1} shoved him back down into his seat.", childName, fatherName);
            }
            else if (choice == 2)
            {
                Console.WriteLine("{0} stayed where he was, frozen beside his father.", childName);
            }
            Console.WriteLine();
            Console.WriteLine("\"Absolutely not,\" {0} said, standing. \"This has gone far enough, Mo. You cannot have him.\"", fatherName);
            Console.WriteLine("Mages began ascending the bleachers on either side of them.");
            Console.WriteLine("\"I will go,\" {0} told his father. \"I will get kicked out. Then I will come home and everything will be the same.\"", childName);
            Console.WriteLine("\"You do not understand,\" {0} said, hauling him to his feet. \"Come on. We are going to have to run.\"", fatherName);
            Console.WriteLine();
            Console.WriteLine("Mini-Game: Escape the Bleachers");
            Console.WriteLine("Which path do they take?");
            Console.WriteLine("1. Push through the center aisle.");
            Console.WriteLine("2. Duck beneath the bleachers.");
            Console.WriteLine("3. Follow the edge toward the hangar doors.");
            Console.Write(">> ");

            int escapeChoice = ReadChoice(1, 3);
            if (escapeChoice == -1) return;
            Console.Clear();

            if (escapeChoice == 1)
            {
                Console.WriteLine("They shove through the center aisle, but the mages close in fast.");
            }
            else if (escapeChoice == 2)
            {
                Console.WriteLine("They duck under the bleachers, but too many feet and metal bars slow them down.");
            }
            else if (escapeChoice == 3)
            {
                Console.WriteLine("They make for the hangar doors, but Master Mo is already waiting.");
            }
            Console.WriteLine();
            Console.WriteLine("They stumbled through the bleachers, but Master Mo stepped in front of them on the hangar floor.");
            Console.WriteLine("\"Enough,\" Master Mo said. \"The boy stays here.\"");
            Console.WriteLine("\"Haven't you killed enough of my family?\" {0} demanded.", fatherName);
            Console.WriteLine();
            Console.WriteLine("Master Mo warned that an untrained mage was dangerous. {0} argued, but Mo would not allow it.", fatherName);
            Console.WriteLine("Two mages wrenched {0} out of his father's grip and dragged him toward Aaron and Tamara.", childName);
            Console.WriteLine();
            Console.WriteLine("Suddenly, a dagger flashed through the air, flying straight toward {0}.", childName);
            Console.WriteLine("Aaron plucked it from the air inches before it reached him.");
            Console.WriteLine("The blade was silver, marked with whorls and scrolls, and the word Semiramis was etched along it.");
            Console.WriteLine();
            Console.WriteLine("\"I guess this is yours, right?\" Aaron said.");
            Console.WriteLine("\"Thanks,\" {0} said, taking the dagger.", childName);
            WriteColored("Semiramis has been added to your invetory.", ConsoleColor.Green);
            Console.WriteLine();
            Console.WriteLine("Master Milagros stepped forward and continued the ceremony.");
            Console.WriteLine("\"I have chosen five,\" she said. \"The first will be Jasper deWinter.\"");
            Console.WriteLine("Jasper walked to his new Master with one hateful look in {0}'s direction.", childName);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("END OF THE IRON TRIAL ARC...");
            Console.WriteLine();
            Console.WriteLine("Press any key to return to the Main Menu.");
            ResetStats();
            Console.ReadKey();
            Console.Clear();

        }

        // Restores the father's health and mana to their starting prologue values for a fresh playthrough.
        static void ResetStats() //Helps to restart the Health and Mana to where they were, instead of reducing them in each gameplay.
        {
            fatherHealth = REDUCED_HEALTH;
            fatherMana = REDUCED_MANA;
        }

        // Displays the basic player instructions and returns to the opening screen.
        static void ShowInstructions()
        {
            Console.WriteLine("GAME DEFINITIONS & INSTRUCTIONS:");
            Console.WriteLine();
            Console.WriteLine("There are Five Elements/Magical Powers: ");
            Console.WriteLine("\t1. Water (weak against Earth magic)");
            Console.WriteLine("\t2. Earth (weak against Air magic)");
            Console.WriteLine("\t3. Fire (weak against Water magic)");
            Console.WriteLine("\t4. Air (weak against Fire magic)");
            Console.WriteLine("\t5. Chaos (Disrupts all. Only a select few can use this element)");
            Console.WriteLine();
            Console.WriteLine("Elementals:");
            Console.WriteLine("\t- Are mages or creatures that have been consumed by the overuse of magic.");
            Console.WriteLine("Chaos-Ridens:");
            Console.WriteLine("\t- Soulless bodies controlled by chaos. Just like zombies with swirly eyes.");
            Console.WriteLine("\t- Be careful on how you deal with them as other form/use of magic may be ineffective.");
            Console.WriteLine();
            Console.WriteLine("Mages:");
            Console.WriteLine("\t- People who have magic abilities and can control surrounding mana.");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("1. Follow the prompts to progress through the story.");
            Console.WriteLine("2. Make choices carefully — they affect the outcome.");
            Console.WriteLine("3. Type 'quit game' during gameplay to return to the Main Menu.");
            Console.WriteLine();
            Console.WriteLine("Press any key to return to the Main Menu...");
            Console.ReadKey();
            Console.Clear();
            OpeningScreen();
        }
    }
}
