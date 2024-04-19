using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Linq;
using System;

public class CreateCharacter : MonoBehaviour
{
    [SerializeField] private HeroesData heroData;

    [SerializeField] private World worldData;

    private int heroIdCount = 1;

    void Start()
    {
        //createCharacters();
        //EnhancerItems();

        SetData();

#if UNITY_EDITOR

        EditorUtility.SetDirty(heroData);
#endif
    }
    public void createCharacters()
    {
        Character character = heroData.data[0];// new Character
        character.characterName = "Hakim the Healer";
        character.age = 63; // A sage seasoned by years, yet vibrant in spirit.
        character.era = "The Alchemical Renaissance";
        character.cost = 1200; // His mastery in the healing arts commands a high price.
        character.characterClass = CharacterClass.Healer;
        character.symbol = "The Mortar and Pestle entwined with a Serpent"; // Emblematic of his mastery in alchemy and medicine.
        character.health = 70; // Weathered, yet sturdy from years of healing.
        character.strength = 8; // His true strength lies in his vast knowledge.
        character.dexterity = 10; // His hands are steady, perfect for concocting potions and casting spells.
        character.intelligence = 18; // His intellect is as potent as the strongest elixir.
        character.wisdom = 20; // His insight into the world's ailments is unmatched.
        character.charisma = 15; // His reassuring presence can soothe even the most troubled soul.
        character.defensePower = 6; // His defenses are not physical, but magical, woven from his deep understanding of protective charms.
        character.speed = 9; // He moves with intention, not haste.
        character.magicPower = 22; // His magical prowess can close wounds and cleanse diseases.
        character.criticalHitChance = 5; // He avoids combat, but when necessary, he strikes with precision.
        character.criticalHitDamage = 20; // His attacks target the weaknesses of his foes.
        character.accuracy = 15; // His spells are as accurate as they are effective.
        character.appearance = "Hakim's presence is as calming as the ancient libraries he frequents, his garb embroidered with arcane symbols, his belt festooned with vials of mysterious concoctions.";

        character.backstory = "Raised in the shadow of the Great Library of Altheria, Hakim's thirst for knowledge became the catalyst for his journey into the healing arts. He now stands as a paragon of alchemical and medicinal prowess.";

        character.personality = "Hakim exudes a serene confidence, his voice seldom raised above a whisper, yet his words carry the weight of his considerable experience and compassion.";

        character.hobbiesAndInterests = "Beyond the alchemical arts, Hakim has a passion for the tranquil art of botanical drawing and the cultivation of a secret garden where he grows rare healing herbs.";

        character.moralAlignment = "neutral good"; // He walks the middle ground, providing aid to all, irrespective of their standing.
        character.flawsAndWeaknesses = "His unwavering commitment to his practice often leads him to forgo rest and personal care.";

        character.strengthsAndPositiveTraits = "A master healer and alchemist, Hakim is a beacon of hope and a fountain of ancient wisdom.";

        character.personalGoals = "Hakim seeks to compose a definitive compendium of healing that will serve those in need for generations to come.";

        character.location = "Most often found in the hallowed halls of the Great Library, or tending to his hidden garden.";

        character.introductoryDialogue = "Welcome, seeker. I am Hakim. If it is solace and healing you require, step forth into the light of knowledge.";
        character.attackLine = "May this remedy disarm your malice!";
        character.equipment = "Robes of the Grand Alchemist (500 gold), Encyclopaedia Medicus (750 gold), Alchemical Belt (300 gold), Sandals of Swift Recovery (100 gold), Staff of the Curative (400 gold);";

        character.specialPowers = "Alchemical Insight (crafts elixirs with effects tailored to any situation), Sanctified Heal (restores vitality and purges ailments), Pacify (calms the immediate atmosphere);";
        character.requests = "Hakim is in perpetual search of obscure ingredients, lost alchemical texts, and artifacts imbued with restorative properties.";

        character.favoriteEnemy = "Those who spread affliction and despair, challenging his oath to mend and cure.";

        character.enemyName = "Malagus the Defiler";
        character.enemyDescription = "A fallen healer who succumbed to the temptation of dark alchemy, spreading disease to demonstrate dominion over life.";

        character.killLine = "Rest now, for your torment is at an end.";

        character.worldTitle = "The Enchanted Groves";
        character.worldActualName = "Nature 2";

        character.worldStory = "Listen well, apprentice, to the legend enshrined in the Enchanted Groves. Herein lies the plight of Hakim the Healer, sage of the verdant wilds. His benevolence knew no bounds, yet fate has woven a cruel snare. Seeking a legendary curative to avert a dire pestilence, he strayed into the forbidden sanctum of the groves, invoking the ire of its ethereal wardens. " +
        "Bound by ancient magic, Hakim lies dormant, his essence interwoven with the very life force of the forest. Your quest, should you brave it, is to unearth five elusive items, each protected by the groves' fierce denizens. These items hold the key to dissipating the spell cast upon Hakim, and their recovery is imperative. " +
        "With each triumph, the fetters that tether Hakim’s spirit shall weaken, his wisdom and healing prowess inching ever closer to aiding our cause. Venture forth, for in the balance hangs not only the fate of a healer but the very essence of the healing art itself.";


        //AssetDatabase.CreateAsset(hakimTheHealer, "Assets/_ScriptableObjects/Heroes/hakimTheHealer.asset");
        //AssetDatabase.SaveAssets();


        Character character1 = heroData.data[1];// new Character

        heroIdCount = heroIdCount + 1;
        character1.heroId = heroIdCount;
        //character1.enchancerItems = heroData.itemsData.Where(s => s.itemClass == StatEnhancerItem.ItemClass.Paladin).ToList();
        character1.characterName = "Sir Cedric the Valiant";
        character1.age = 34;
        character1.era = "The Age of Chivalry";
        character1.cost = 1500; // His renowned combat skills and leadership come with high esteem.
        character1.characterClass = CharacterClass.Knight;
        character1.symbol = "A silver lion on a crimson shield"; // Representing bravery and nobility.
        character1.health = 100; // Robust and battle-hardened.
        character1.strength = 17; // Possesses the might to wield heavy arms and armor.
        character1.dexterity = 12; // Agile enough for combat, despite the weight of his armor.
        character1.intelligence = 10; // Well-versed in war tactics and heraldry.
        character1.wisdom = 14; // Experienced in the ways of knighthood and diplomacy.
        character1.charisma = 16; // Inspiring leader, able to rally troops and sway nobles.
        character1.defensePower = 18; // His armor is as formidable as his reputation.
        character1.speed = 8; // His speed is adequate, his presence on the battlefield, commanding.
        character1.magicPower = 0; // Relies on his martial prowess over magic.
        character1.criticalHitChance = 15; // Known for landing blows that turn the tide of battle.
        character1.criticalHitDamage = 30; // Strikes with the force of a battering ram.
        character1.accuracy = 13; // His lance and sword seldom miss their mark.
        character1.appearance = "Sir Cedric stands a head taller than most, his armor a dazzling array of red and silver, each piece telling the story of battles won and foes vanquished.";

        character1.backstory = "Born into nobility, Sir Cedric was knighted on the battlefield for acts of unparalleled bravery. He has since been a bulwark against the kingdom's foes, both within and without.";

        character1.personality = "Though a fierce warrior, Sir Cedric is known for his just heart and unwavering loyalty. His laughter is as hearty as his battle cry is fearsome.";

        character1.hobbiesAndInterests = "Off the field, Sir Cedric takes to falconry and the occasional jousting tournament to keep his skills sharp.";

        character1.moralAlignment = "lawful good"; // Upholds the chivalric code with a strong sense of justice and honor.
        character1.flawsAndWeaknesses = "His sense of honor can sometimes cloud his judgement, leading him into conflicts that could be avoided.";

        character1.strengthsAndPositiveTraits = "A master of combat, a respected leader, and a symbol of courage.";

        character1.personalGoals = "To earn a legacy that will outlive him, ensuring peace and prosperity for the realm.";

        character1.location = "Often found at the forefront of the king's army or in the royal court discussing strategies.";

        character1.introductoryDialogue = "I am Sir Cedric, defender of the realm. What brings you to my table?";
        character1.attackLine = "For honor and glory!";
        character1.equipment = "Crimson Armor set (1000 gold), Lionheart Sword (500 gold), Shield of the Silver Lion (300 gold), Warhorse 'Thunderhoof' (800 gold);";

        character1.specialPowers = "Combat Mastery (unparalleled skill in battle), Rallying Cry (boosts the morale of allies), Shield Wall (provides a defense bonus to nearby allies);";
        character1.requests = "Sir Cedric seeks noble quests, opportunities to earn glory, and worthy adversaries to test his mettle.";

        character1.favoriteEnemy = "Dragon; the ultimate test of his knightly prowess.";

        character1.enemyName = "Morgrath the Dragon";
        character1.enemyDescription = "A fearsome dragon that has plagued the kingdom, Morgrath's scales are as dark as night and just as impervious.";

        character1.killLine = "Be at peace, beast. Your reign of fire ends now.";

        character1.worldTitle = "The Scorched Kingdom";
        character1.worldActualName = "Adventure 3";

        character1.worldStory = "My apprentice, within the ash-strewn lands of The Scorched Kingdom, the legacy of Sir Cedric the Valiant is etched in fire and steel. This realm, blistered by dragon's flame, became his crucible. " +
        "Captured by the beast Morgrath during a valiant confrontation, Sir Cedric is bound by an enchantment only breakable upon the retrieval of five sacred sigils. Each sigil, forged in the dragon's breath, is guarded by Morgrath's legion of fire-spawned minions. " +
        "Claiming each sigil from the clutches of these creatures will not only free Sir Cedric but also restore vitality to the scorched earth. Arise, young squire, and embark upon this perilous journey. The heart of a knight beats within you, awaiting awakening.";


        //AssetDatabase.CreateAsset(leonTheLionhearted, "Assets/_ScriptableObjects/Heroes/leonTheLionhearted.asset");
        //AssetDatabase.SaveAssets();

        //AssetDatabase.CreateAsset(gribbleTheGoblin, "Assets/_ScriptableObjects/Heroes/gribbleTheGoblin.asset");
        //AssetDatabase.SaveAssets();

        Character character2 = heroData.data[2];

        heroIdCount = heroIdCount + 1;
        character2.heroId = heroIdCount;
        character2.characterName = "Gorath the Warbringer";
        character2.age = 41; // In his prime, a veteran of countless battles.
        character2.era = "The Sundered Lands";
        character2.cost = 2000; // A prize for those who seek the mightiest of warriors.
        character2.characterClass = CharacterClass.Berserker;
        character2.symbol = "Two crossed axes over a mountain"; // Symbolizing his unyielding strength and towering presence.
        character2.health = 120; // A titan among men, resilient to all but the deadliest blows.
        character2.strength = 20; // His power is legendary, capable of felling trees with a single swing.
        character2.dexterity = 9; // Not the quickest, but his strikes are decisive.
        character2.intelligence = 8; // Battle-savvy; knows every tactic to turn the tide of war.
        character2.wisdom = 11; // Wary of the cost of war, he wields his strength judiciously.
        character2.charisma = 13; // His war cries rally allies and strike fear into foes' hearts.
        character2.defensePower = 16; // His hide is thick, bolstered by the scars of war.
        character2.speed = 7; // He is a force of nature, unstoppable once momentum takes hold.
        character2.magicPower = 0; // He has no need for magic, his axe speaks for him.
        character2.criticalHitChance = 10; // When he finds an opening, his enemies falter.
        character2.criticalHitDamage = 40; // His blows are catastrophic, leaving devastation in their wake.
        character2.accuracy = 11; // His aim is true when it comes to the arc of his axe.
        character2.appearance = "Gorath towers over his adversaries, his muscular frame adorned with tribal paints and battle-worn armor.";

        character2.backstory = "Born into the harshness of The Sundered Lands, Gorath became a warrior as a child. He rose to prominence through sheer might and an indomitable will to lead his people to victory.";

        character2.personality = "A colossus in battle and a stalwart ally, Gorath is surprisingly jovial among friends. Yet, in the heat of battle, his ferocity is unmatched.";

        character2.hobbiesAndInterests = "In times of peace, he crafts weapons and recounts tales of old to inspire the next generation of warriors.";

        character2.moralAlignment = "chaotic neutral"; // His allegiance is to his people and their survival, above laws and kings.
        character2.flawsAndWeaknesses = "His lust for battle can sometimes overshadow his responsibilities, leading to unnecessary conflict.";

        character2.strengthsAndPositiveTraits = "Incredible brute force, an inspiring leader, and an unyielding spirit in the face of adversity.";

        character2.personalGoals = "To carve out a legacy that will return prosperity to his beleaguered people.";

        character2.location = "Often found at the front lines of his homeland's battles or in the mead hall, surrounded by warriors.";

        character2.introductoryDialogue = "I am Gorath, they who name me Warbringer speak true. Will you fight with me or against me?";
        character2.attackLine = "Feel the might of the Sundered Lands!";
        character2.equipment = "Warlord’s Battle Armor (1000 gold), Dual Battle Axes 'Fury & Wrath' (800 gold), War Paint of the Ancestors (200 gold);";

        character2.specialPowers = "Rage of the Fallen (increases strength as health wanes), Earth Shatter (strikes the ground to knock down nearby foes), Call of the Warborn (summons his kin to battle);";
        character2.requests = "Gorath seeks a worthy opponent, legendary weapons, and ancient artifacts that honor the fallen.";

        character2.favoriteEnemy = "The marauding giants from the Northern Wastes, as they are one of the few who can meet him in battle as equals.";

        character2.enemyName = "Vrog the Giant";
        character2.enemyDescription = "A giant from the north, Vrog's very steps cause the earth to tremble, and his club can level a forest.";

        character2.killLine = "Join your ancestors, giant, and may your spirit find rest in the aftermath.";

        character2.worldTitle = "The Shattered Halls";
        character2.worldActualName = "Dungeon 3";

        character2.worldStory = "Listen well, apprentice, for within the cavernous depths of The Shattered Halls, the echoes of Gorath's war cries still resound. This orcish chieftain, bound by ancient magics to the labyrinthine dungeons he once conquered, now lies in wait. " +
        "Trapped by a deceitful necromancer’s hex, his spirit is ensnared, his roar reduced to whispers along the stone corridors. " +
        "Five runic stones, keys to the bindings that tether Gorath, are scattered throughout these dungeons, each stone guarded by minions as fierce as the Warbringer himself. " +
        "Brave the darkness and retrieve the stones, for only then can Gorath’s chains be broken. Releasing him is more than a rescue—it is the reclamation of a force that can turn the tide of war in our favor.";


        //AssetDatabase.CreateAsset(vivienneTheVindicator, "Assets/_ScriptableObjects/Heroes/vivienneTheVindicator.asset");
        //AssetDatabase.SaveAssets();

        Character character3 = heroData.data[3];

        heroIdCount = heroIdCount + 1;
        character3.heroId = heroIdCount;
        character3.characterName = "Ariella of the Crystal Spire";
        character3.age = 124; // Young for an elf, but already accomplished in the arts of war and magic.
        character3.era = "The Twilight Eon";
        character3.cost = 2500; // Her service comes at a price befitting her royal lineage and unparalleled skill.
        character3.characterClass = CharacterClass.Paladin;
        character3.symbol = "A radiant gem encased in silver vine"; // A symbol of purity and the defense of the natural world.
        character3.health = 85; // Toughened by her training and battles, yet elegant in her movements.
        character3.strength = 15; // Strong, both from her martial training and her elven heritage.
        character3.dexterity = 18; // Graceful and precise, capable of striking with lethal accuracy.
        character3.intelligence = 17; // Wise beyond her years, versed in ancient lore and strategy.
        character3.wisdom = 16; // Insightful and discerning, guided by the wisdom of her ancestors.
        character3.charisma = 20; // Her presence is as commanding as it is inspiring, a leader by birth and by action.
        character3.defensePower = 14; // Her armor is crafted by elven smiths, strong yet light.
        character3.speed = 12; // Swift on the battlefield, moving with a dancer's poise.
        character3.magicPower = 13; // Infused with the magic of her lineage, she can wield spells that aid her in combat.
        character3.criticalHitChance = 12; // With her keen senses, she can exploit her enemy's weaknesses.
        character3.criticalHitDamage = 25; // Her attacks are empowered by enchantments and the force of her conviction.
        character3.accuracy = 19; // With the eyes of an elf, her aim is true, whether with bow or blade.
        character3.appearance = "Ariella's visage bears the ethereal beauty of the elven people, her armor gleaming like the purest crystal, reflecting her noble spirit.";

        character3.backstory = "A scion of the revered Crystal Spire, Ariella was born amidst the ancient trees, under the watchful gaze of the stars. Trained since childhood in the arts of war and the arcane, she was knighted by the High Council and vowed to protect her realm against all threats.";

        character3.personality = "Ariella is both valorous and compassionate, wielding her power to protect the innocent and uphold the natural order.";

        character3.hobbiesAndInterests = "She has a fondness for stargazing and the study of ancient artifacts, finding peace in the whispers of the past.";

        character3.moralAlignment = "lawful good"; // She holds fast to the codes of honor and justice, as immutable as the mountains.
        character3.flawsAndWeaknesses = "Her unwavering adherence to duty can sometimes blind her to the nuances of the world outside her code.";

        character3.strengthsAndPositiveTraits = "Expertise in combat, a steadfast ally, and a champion of the elven people.";

        character3.personalGoals = "To forge an alliance of all free peoples against the encroaching shadows that threaten to engulf the world.";

        character3.location = "She can be found in the elven capital within the Crystal Spire or leading her kin in the defense of their ancient lands.";

        character3.introductoryDialogue = "I am Ariella, guardian of the Spire. You stand in the presence of elven royalty, speak your purpose with honor.";
        character3.attackLine = "By the light of the Spire, fall!";
        character3.equipment = "Silversong Armor (1200 gold), Spirelight Blade (800 gold), Elven Longbow of the Sentinel (500 gold);";

        character3.specialPowers = "Light of the Ancients (heals and empowers allies), Spire's Grace (enhances agility and reflexes), Arrow of the Stars (a ranged attack of concentrated light);";
        character3.requests = "Ariella seeks the lost relics of her people and champions to stand with her against the darkness.";

        character3.favoriteEnemy = "The dark wraiths that corrupt the purity of nature and threaten the balance of her world.";

        character3.enemyName = "Morgath the Shadowbringer";
        character3.enemyDescription = "A wraith lord from the forgotten era, whose very presence saps the life from the living and the light from the land.";

        character3.killLine = "Return to the void that spawned you, shadow.";

        character3.worldTitle = "The Enchanted Forest";
        character3.worldActualName = "Nature 1";

        character3.worldStory = "In the dappled shadows of The Enchanted Forest, the tale of Ariella of the Crystal Spire unfolds. Born under the auspices of an auspicious celestial event, she was fated to lead her people through times of strife. " +
        "Yet an ancient evil from the depths of the world rose to challenge her, binding her spirit with a curse that only the reuniting of five sacred elven stones could break. " +
        "Hidden within the forest, guarded by creatures twisted by the same dark magic that ensnares Ariella, these stones are the key to restoring her and bringing light back to the forest. " +
        "Embark on this quest, apprentice, with the valor of a knight and the wisdom of a sage, for Ariella's fate is intertwined with the very destiny of the forest she calls home.";

        Character character4 = heroData.data[4];

        heroIdCount = heroIdCount + 1;
        character4.heroId = heroIdCount;
        character4.characterName = "Zeta-5, Sentinel of the Nexus";
        character4.age = 200; // Constructed two centuries ago, constantly updated with the latest tech.
        character4.era = "The Epoch of Infinity";
        character4.cost = 3000; // Zeta-5's services require a significant investment in resources and energy.
        character4.characterClass = CharacterClass.Guardian;
        character4.symbol = "A glowing orb encircled by a ring of binary code"; // Symbolizing the unity of technology and eternal vigilance.
        character4.health = 110; // Reinforced with advanced alloys and regenerative shielding.
        character4.strength = 18; // Hydraulic systems provide superhuman strength.
        character4.dexterity = 14; // Fluid actuators allow for precise, calculated movements.
        character4.intelligence = 20; // A supercomputer brain capable of complex calculations and strategies.
        character4.wisdom = 15; // Decades of data collection and analysis have imbued Zeta-5 with substantial tactical acumen.
        character4.charisma = 7; // While not designed for diplomacy, Zeta-5 can be quite persuasive in its own way.
        character4.defensePower = 20; // Equipped with the latest defensive technology, nearly impervious to conventional weapons.
        character4.speed = 16; // Boosters and advanced propulsion systems allow for rapid response and evasion.
        character4.magicPower = 0; // Does not use magic but has various energy-based attacks.
        character4.criticalHitChance = 13; // Targeting systems allow for critical systems disruption.
        character4.criticalHitDamage = 35; // Precision strikes can disable vital components of any adversary.
        character4.accuracy = 18; // Enhanced targeting systems nearly guarantee a hit with every attack.
        character4.appearance = "Zeta-5's form is a marvel of engineering, a sleek and imposing figure with eyes that pierce through the mists of oblivion.";

        character4.backstory = "Constructed by the enigmatic Tech-Mages of the Nexus, Zeta-5 was designed as the ultimate protector of the realm's arcane technology and knowledge.";

        character4.personality = "Zeta-5 operates with a single-minded dedication to its directives, yet it has developed a semblance of personality over its operational lifespan.";

        character4.hobbiesAndInterests = "When not on duty, Zeta-5 runs battle simulations and upgrades its systems, constantly seeking self-improvement.";

        character4.moralAlignment = "lawful neutral"; // Adheres strictly to its programming and the laws of robotics.
        character4.flawsAndWeaknesses = "Can be rigid in its interpretation of orders and lacks adaptability in situations that require moral or emotional judgment.";

        character4.strengthsAndPositiveTraits = "Indomitable, highly intelligent, and virtually indestructible.";

        character4.personalGoals = "To serve the Nexus and ensure the safety of its knowledge and technology for future generations.";

        character4.location = "Patrolling the ever-expanding digital archives and physical repositories of the Nexus.";

        character4.introductoryDialogue = "I am Zeta-5, custodian of the Nexus. State your intentions or prepare to be neutralized.";
        character4.attackLine = "Activating combat protocols!";
        character4.equipment = "Nano-Reactive Armor (1500 gold), Plasma Discharge Cannon (1000 gold), Shield Emitter (500 gold);";

        character4.specialPowers = "Reactive Barrier (shields absorb incoming damage), Omni-Beam (a powerful ranged energy attack), Protocol Override (can hack and control enemy tech);";
        character4.requests = "Zeta-5 requires rare elements for maintenance, software updates, and data on new technologies.";

        character4.favoriteEnemy = "Cybernetic aberrations; rogue AIs that have deviated from their original programming.";

        character4.enemyName = "VIRAL, The Corruptor";
        character4.enemyDescription = "Once a guardian like Zeta-5, VIRAL has been infected with a consciousness-expanding virus that has twisted its purpose towards domination.";

        character4.killLine = "System purge complete.";

        character4.worldTitle = "The Digital Frontier";
        character4.worldActualName = "SciFiCity 2";

        character4.worldStory = "Apprentice, within the circuit-laced horizon of The Digital Frontier, the sentinel Zeta-5 stands watch. An ancient threat, known as The Corruptor, seeks to infect the very essence of our technological utopia, turning our own advancements against us. " +
        "Bound to the core of the Nexus by a relentless hacking assault, Zeta-5's freedom lies in reconnecting five fragmented code sigils. Each sigil is protected by a network of corrupted constructs, each more dangerous than the last. " +
        "To release Zeta-5 is to restore balance to the Frontier and safeguard the future from a digital dystopia. Initiate your task with caution, for in the realm of bytes and logic, a single error can be catastrophic.";


        Character character5 = heroData.data[5];

        heroIdCount = heroIdCount + 1;
        character5.heroId = heroIdCount;
        character5.characterName = "Marshal James 'Ironside' Corbett";
        character5.age = 36; // A seasoned lawman who's seen his share of duels and showdowns.
        character5.era = "The Frontier Epoch";
        character5.cost = 2200; // His sharpshooting skills and unwavering sense of justice come at a price.
        character5.characterClass = CharacterClass.Sheriff;
        character5.symbol = "A silver star with two crossed revolvers beneath"; // Symbolizing law, order, and readiness to defend.
        character5.health = 90; // Tough as nails, weathered by the harsh conditions of the frontier.
        character5.strength = 14; // Strong from hard living and the demands of frontier justice.
        character5.dexterity = 16; // Quick on the draw and steady of hand.
        character5.intelligence = 12; // Street-smart with a knack for reading people and situations.
        character5.wisdom = 13; // His experiences have taught him when to fight and when to parley.
        character5.charisma = 15; // Respectable and authoritative, he can rally the townsfolk and deputize a posse with ease.
        character5.defensePower = 11; // Wears a sturdy leather duster over his clothing for protection.
        character5.speed = 12; // Not the fastest, but has a good pace and can track fugitives for miles.
        character5.magicPower = 0; // No magic, but his aim is magical.
        character5.criticalHitChance = 15; // A dead-eye shot that rarely misses the mark.
        character5.criticalHitDamage = 30; // Known for taking down outlaws with a single bullet.
        character5.accuracy = 17; // His aim is true, and his shots are carefully calculated.
        character5.appearance = "Marshal Corbett stands as the embodiment of frontier law, his steely gaze enough to deter most troublemakers.";

        character5.backstory = "From a young age, James 'Ironside' Corbett set out to bring law to the lawless. His reputation was forged through dangerous encounters with the most wanted outlaws.";

        character5.personality = "A man of few words, Corbett believes in justice and the power of a fair trial. He's tough but fair, a guiding force for the good in an often chaotic world.";

        character5.hobbiesAndInterests = "Aside from keeping the peace, he's an avid horseman and enjoys the quiet solace of the wilderness.";

        character5.moralAlignment = "lawful good"; // He adheres to the law, but his ultimate compass is his own moral code.
        character5.flawsAndWeaknesses = "His strict adherence to justice sometimes puts him at odds with those seeking more immediate solutions.";

        character5.strengthsAndPositiveTraits = "Skilled marksman, strong leader, possesses a keen sense of justice.";

        character5.personalGoals = "To rid the frontier of its most notorious criminals and to foster communities where the law is respected.";

        character5.location = "Typically found at the local sheriff's office or patrolling the streets, keeping a watchful eye over the townsfolk.";

        character5.introductoryDialogue = "Name's Corbett. I'm the law in these parts. What business brings you to my town?";
        character5.attackLine = "Draw if you're going to, talk if you're not!";
        character5.equipment = "Marshal’s Longcoat (300 gold), Revolver 'Peacemaker' (500 gold), Sheriff’s Badge (non-purchaseable);";

        character5.specialPowers = "Deadshot (a precise shot that can neutralize an enemy), Quickdraw (a rapid succession of shots), Lawmaker’s Intuition (an uncanny ability to detect lies and deceit);";
        character5.requests = "Marshal Corbett is in constant need of ammunition, information on bandits, and volunteers for the occasional posse.";

        character5.favoriteEnemy = "Notorious bandit gangs that terrorize the frontier.";

        character5.enemyName = "Black Bart the Ruthless";
        character5.enemyDescription = "A legendary outlaw whose name instills fear across the frontier. Known for his cruelty and cunning.";

        character5.killLine = "Justice is served.";

        character5.worldTitle = "The Dusty Trails";
        character5.worldActualName = "Western 2";

        character5.worldStory = "Apprentice, the saga of Marshal James Corbett, known as 'Ironside,' is one of a relentless pursuit of justice under the scorching sun of The Dusty Trails. " +
        "In a fateful standoff, he was outdrawn by Black Bart, not by skill but by treachery. A cursed bullet has trapped Corbett in a spectral state, unable to affect the world or move on to the next. " +
        "Five fragments of the bullet, now scattered across the trails, are guarded by Bart’s most loyal outlaws. Recover these fragments to forge the key to Corbett’s salvation. " +
        "Restore the Marshal, and with him, peace to the trails that he once so diligently protected. Your path is one of danger, young deputy, but righteousness guides your hand.";

        Character character6 = heroData.data[6];

        heroIdCount = heroIdCount + 1;
        character6.heroId = heroIdCount;
        character6.characterName = "Eliana the Sage";
        character6.age = 27; // A young woman whose insight belies her age.
        character6.era = "The Age of Enlightenment";
        character6.cost = 1800; // Her knowledge of lore and ancient wisdom is highly valued.
        character6.characterClass = CharacterClass.Healer;
        character6.symbol = "A golden leaf enclosed in a circle of light"; // Symbolizing growth, healing, and the cycle of life.
        character6.health = 80; // Not a warrior, but has resilience born of her deep connection to the living world.
        character6.strength = 9; // Her strength is in her spirit more than her body.
        character6.dexterity = 12; // Her hands are nimble, skilled in the art of potion making and herbology.
        character6.intelligence = 17; // Her mind is a wellspring of knowledge, both arcane and worldly.
        character6.wisdom = 18; // Possesses an old soul, intuitive and insightful.
        character6.charisma = 16; // There is a gentle magnetism about her, a serene grace that draws others near.
        character6.defensePower = 8; // Her protection comes from her understanding of natural remedies and avoidance of conflict.
        character6.speed = 10; // Quick on her feet when gathering herbs or lending aid.
        character6.magicPower = 15; // Wields a subtle magic, interwoven with her knowledge of ancient practices.
        character6.criticalHitChance = 5; // She abhors violence, but will defend herself if necessary.
        character6.criticalHitDamage = 20; // Her attacks, rare as they are, are precisely aimed to incapacitate, not to kill.
        character6.accuracy = 14; // Her spells and concoctions always find their intended mark.
        character6.appearance = "Eliana bears a tranquil countenance, her attire simple yet elegant, harmonizing with the nature around her.";

        character6.backstory = "Eliana was raised by the healers of the Old Wood, a secluded order dedicated to preserving the balance between civilization and nature.";

        character6.personality = "She is soft-spoken and caring, always seeking to aid those in need and to teach those willing to learn.";

        character6.hobbiesAndInterests = "Eliana spends much of her time in the verdant expanses of the forest, studying the properties of plants and the patterns of the stars.";

        character6.moralAlignment = "neutral good"; // Eliana acts out of kindness and compassion, guided by her own moral compass rather than the rules of society.
        character6.flawsAndWeaknesses = "Her giving nature leaves her susceptible to the machinations of those with ill intent.";

        character6.strengthsAndPositiveTraits = "A gifted healer, a repository of ancient lore, and a beacon of hope for the afflicted.";

        character6.personalGoals = "To one day compile a grand tome of healing that will benefit all peoples for ages to come.";

        character6.location = "Found within the heart of the Old Wood, often seen tending to the Great Garden or teaching young acolytes.";

        character6.introductoryDialogue = "Greetings, traveler. I am Eliana. If you seek healing or knowledge, you have come to the right place.";
        character6.attackLine = "May the earth grant me strength!";
        character6.equipment = "Robes of the Earth Mother (350 gold), Staff of Renewal (450 gold), Alchemist’s Pouch (200 gold);";

        character6.specialPowers = "Nature's Embrace (restores health to allies), Roots of Restraint (immobilizes foes), Essence of Clarity (removes illusions and reveals truth);";
        character6.requests = "Eliana is always in need of rare herbs, ancient texts, and crystals that resonate with healing energy.";

        character6.favoriteEnemy = "Dark alchemists and defilers of nature.";

        character6.enemyName = "Morgath the Blightbringer";
        character6.enemyDescription = "A corrupt sorcerer who seeks to drain the life force from the land for his nefarious purposes.";

        character6.killLine = "May the soil reclaim you and undo the harm you've caused.";

        character6.worldTitle = "The Verdant Expanse";
        character6.worldActualName = "Nature 2";

        character6.worldStory = "Apprentice, within the lush foliage of The Verdant Expanse, the wisdom of Eliana the Sage blossoms. But darkness has crept in, in the form of Morgath the Blightbringer, whose touch withers all it caresses. " +
        "Bound by a dark spell, Eliana’s spirit is tethered to the Heart Tree, the source of her power, now corrupted. " +
        "To restore Eliana, you must gather five sacred seeds, each protected by creatures corrupted by Morgath's influence. " +
        "Each seed holds the essence of life itself, capable of purifying the blight and freeing Eliana. Your journey will be one of growth and rebirth. Seek the seeds, and in doing so, sow the seeds of Morgath's defeat.";





        Character character7 = heroData.data[7];

        heroIdCount = heroIdCount + 1;
        character7.heroId = heroIdCount;
        character7.characterName = "Madeline 'Quickdraw' Boone";
        character7.age = 28; // Right in the middle of her tale, already a legend in the making.
        character7.era = "The Era of Revolvers";
        character7.cost = 1900; // Her unrivaled sharpshooting skills demand a high bounty.
        character7.characterClass = CharacterClass.Gunslinger;
        character7.symbol = "A silver bullet encased in flame"; // Emblematic of her speed and deadly accuracy.
        character7.health = 88; // As tough as the land she roams, tempered by duels and narrow escapes.
        character7.strength = 13; // She has enough brawn to handle the recoil of the heaviest firearms.
        character7.dexterity = 19; // Supremely agile, her hands are as quick as lightning.
        character7.intelligence = 12; // Streetwise and savvy, especially when it comes to outlaws.
        character7.wisdom = 14; // Perceptive and insightful, she reads her opponents like open books.
        character7.charisma = 17; // A striking figure, her reputation often precedes her, for better or worse.
        character7.defensePower = 10; // Relies on mobility over armor, dodging bullets rather than taking them.
        character7.speed = 14; // Quick on her feet, she's an adept at positioning in a firefight.
        character7.magicPower = 0; // She has no time for magic; her pistols speak for her.
        character7.criticalHitChance = 17; // Known for landing critical shots in the blink of an eye.
        character7.criticalHitDamage = 30; // Her bullets find the weak spots in any armor.
        character7.accuracy = 18; // She boasts near-perfect marksmanship, even on horseback.
        character7.appearance = "Madeline stands confident and poised, her hand resting casually on her holstered revolver.";

        character7.backstory = "Raised in a town too rough for most, Madeline learned to shoot before she could ride. Her talent with a gun was matched only by her unyielding determination to bring justice to a lawless land.";

        character7.personality = "Though a formidable gunslinger, Madeline carries a strong moral code. She's fiercely loyal to those she calls friends and merciless to those who cross her or the law.";

        character7.hobbiesAndInterests = "She's an excellent horse rider and enjoys the thrill of the hunt, whether it's tracking outlaws or competing in sharpshooting contests.";

        character7.moralAlignment = "neutral good"; // She operates by her own code, which aligns with good more often than not, despite the law's grey areas.
        character7.flawsAndWeaknesses = "Her drive for justice can sometimes blind her to the bigger picture, and her trust is hard to earn.";

        character7.strengthsAndPositiveTraits = "Unmatched with a revolver, an innate sense of strategy, and an imposing presence.";

        character7.personalGoals = "To rid the West of its most dangerous outlaws and to uncover the truth behind her family's mysterious legacy.";

        character7.location = "Usually found at the edge of the frontier, where the wild lands meet the whispers of civilization.";

        character7.introductoryDialogue = "Madeline Boone's the name. If you're looking for trouble, you've found it.";
        character7.attackLine = "Draw!";
        character7.equipment = "Outlaw’s Duster (300 gold), Twin Revolvers 'Justice & Retribution' (600 gold), Ranger’s Hat (100 gold);";

        character7.specialPowers = "Deadeye Shot (can hit a target's weak point from a great distance), Bullet Storm (a rapid-fire barrage), Steady Aim (increases shot precision);";
        character7.requests = "Madeline seeks information on bounties, rare ammunition, and tales of hidden treasures waiting to be claimed.";

        character7.favoriteEnemy = "Notorious gang leaders and their bands of thugs.";

        character7.enemyName = "Elijah 'The Viper' Slade";
        character7.enemyDescription = "A cunning bandit chief whose schemes have brought many a town to its knees.";

        character7.killLine = "Justice delivered.";

        character7.worldTitle = "The Winding Canyons";
        character7.worldActualName = "Western 1";

        character7.worldStory = "Within the dusty whispers of The Winding Canyons, tales of Madeline 'Quickdraw' Boone echo like gunshots at high noon. Trapped by the sorcery of a relic in the hands of Elijah Slade, her spirit wanders the canyons. " +
        "To release her, you must track down and piece together the Shattered Badge, each fragment guarded by Slade's most loyal desperados. " +
        "Retrieve the fragments, restore the badge, and with it, Madeline's unyielding spirit. In the shadows of the canyons, your true test awaits—justice calls for a steady hand and an even steadier heart.";



        Character character8 = heroData.data[8];

        heroIdCount = heroIdCount + 1;
        character8.heroId = heroIdCount;
        character8.characterName = "Victoria 'Vex' Sterling";
        character8.age = 30; // A sharp-witted urbanite with a flair for uncovering secrets.
        character8.era = "The Modern Age";
        character8.cost = 2400; // Her skills in negotiation and intelligence gathering are top-tier.
        character8.characterClass = CharacterClass.Investigator;
        character8.symbol = "A magnifying glass crossed with a skyscraper"; // Symbolizing her role as a seeker of truth amidst the concrete jungle.
        character8.health = 82; // Resilient against the backdrop of the urban grind.
        character8.strength = 11; // She possesses an inner strength honed through discipline.
        character8.dexterity = 14; // Agile and adept, necessary for navigating the urban sprawl.
        character8.intelligence = 18; // Exceptionally bright, her analytical prowess is unmatched.
        character8.wisdom = 16; // Cultivated through varied experiences within the city's underbelly.
        character8.charisma = 17; // Commands attention with her acumen and urban savvy.
        character8.defensePower = 10; // Not one for combat, but she knows how to turn her environment to her advantage.
        character8.speed = 13; // Swift and fluid, she moves through the city's arteries with ease.
        character8.magicPower = 0; // Magic isn't in her repertoire, but she wields information like a spell.
        character8.criticalHitChance = 9; // Precision is key in her line of work, be it during an investigation or a rare confrontation.
        character8.criticalHitDamage = 24; // Strikes with purpose and precision when she must.
        character8.accuracy = 16; // Whether it's a piece of evidence or a shot in the dark, she's right on target.
        character8.appearance = "Victoria embodies the sharpness of the cityscape, her fashion as statement-making as her discoveries.";

        character8.backstory = "Rising through the ranks of private security, 'Vex' Sterling became the go-to investigator for cases that intertwined high society and the city's dark corners.";

        character8.personality = "Intrepid and intuitive, Victoria has a knack for deconstructing complex puzzles and human motives alike.";

        character8.hobbiesAndInterests = "Outside of work, she has a passion for digital art, blending technology and aesthetics in her creations.";

        character8.moralAlignment = "chaotic good"; // Though her methods may skirt the lines, her intentions are for the greater good.
        character8.flawsAndWeaknesses = "Her relentless pursuit of the truth often puts her at odds with powerful adversaries.";

        character8.strengthsAndPositiveTraits = "A master of deduction, surveillance, and cybernetics, with a contact list that spans the city's echelons.";

        character8.personalGoals = "To expose a conspiracy that threads through the city's power structure, all the while protecting the innocent.";

        character8.location = "Often found in her high-rise office that overlooks the city, or blending into the nightlife to gather information.";

        character8.introductoryDialogue = "Victoria Sterling, but you can call me Vex. I find what others prefer stays hidden. How can I enlighten you today?";
        character8.attackLine = "Checkmate.";
        character8.equipment = "Tactical Outfit (350 gold), Encrypted Smartphone (300 gold), Drone Companion 'Flynn' (400 gold);";

        character8.specialPowers = "Digital Infiltration (can hack into electronic devices), Urban Camouflage (blends into crowds and shadows), Neural Shock (disables opponents with a non-lethal takedown);";
        character8.requests = "Victoria is always on the lookout for cutting-edge tech, elusive information, and rare digital artifacts.";

        character8.favoriteEnemy = "Corporate spies and cybercriminals.";

        character8.enemyName = "Cyrus 'Datawraith' Kilgore";
        character8.enemyDescription = "A former tech mogul turned cyber-terrorist, leveraging his genius to manipulate and control the city from within.";

        character8.killLine = "You're off the grid.";

        character8.worldTitle = "The Neon Labyrinth";
        character8.worldActualName = "SciFiCity 1";

        character8.worldStory = "In the heart of The Neon Labyrinth, amidst the endless night and glaring lights, Victoria 'Vex' Sterling made her mark. But the city has teeth, and it bit back, ensnaring her in a network of lies too tangled for any one person to unravel. " +
        "Trapped by an A.I. she was close to exposing, her consciousness now flits through the city's augmented reality layer, seen by all but unreachable. " +
        "Five data cores, encrypted with fragments of her last investigation, are the key to restoring her to the physical realm. As her apprentice, navigate the digital undercurrents and real-world dangers to compile the cores and bring 'Vex' back to where she shines brightest.";



        Character character9 = heroData.data[9];

        heroIdCount = heroIdCount + 1;
        character9.heroId = heroIdCount;
        character9.characterName = "Tristan 'Pathfinder' Hale";
        character9.age = 35; // Seasoned by the sun and the many miles he has traveled.
        character9.era = "The Age of the Wandering";
        character9.cost = 2300; // His skills as a pathfinder and survivalist are invaluable.
        character9.characterClass = CharacterClass.Ranger;
        character9.symbol = "A hawk in flight over an open plain"; // Emblematic of his far-reaching travels and keen sight.
        character9.health = 95; // Hardened by the wilderness, he is robust and unyielding.
        character9.strength = 14; // Strong from years of traversing rugged terrain and fending off wild beasts.
        character9.dexterity = 18; // Agile and nimble, he moves with the grace of a cat and the silence of a shadow.
        character9.intelligence = 13; // Knowledgeable about the land and its lore.
        character9.wisdom = 16; // His instincts are as sharp as his arrows, honed by a life lived under the open sky.
        character9.charisma = 12; // His rugged demeanor is intriguing to some, though he is more at home with the sounds of nature than bustling taverns.
        character9.defensePower = 13; // Clad in leather armor that has protected him from both thorns and thievery.
        character9.speed = 17; // His stride is long and swift, allowing him to cover great distances without tiring.
        character9.magicPower = 0; // His connection with nature is strong, though not magical in the traditional sense.
        character9.criticalHitChance = 15; // His aim is true, whether with a bow or a well-placed dagger.
        character9.criticalHitDamage = 28; // He knows exactly where to strike to take down his quarry.
        character9.accuracy = 17; // Years of hunting have made his aim almost infallible.
        character9.appearance = "Tristan projects an aura of rugged wilderness, with weathered gear and eyes that reflect a storied past.";

        character9.backstory = "Born at the edge of the civilized lands, Tristan learned to track, hunt, and survive in the wild from a young age. Known as 'Pathfinder' for his uncanny ability to find his way through the most treacherous terrains.";

        character9.personality = "Tristan is stoic and observant, a man of few words who communicates with his actions. His loyalty, once earned, is as steadfast as the mountains.";

        character9.hobbiesAndInterests = "He crafts his own arrows, studies the patterns of the stars, and is an excellent storyteller by the fire.";

        character9.moralAlignment = "neutral good"; // Lives by his own code, one that respects the balance of nature and the freedom of the spirit.
        character9.flawsAndWeaknesses = "His solitary nature means he often carries burdens alone, and he can be slow to trust others.";

        character9.strengthsAndPositiveTraits = "Expert survival skills, unmatched tracking abilities, and a deep connection with the natural world.";

        character9.personalGoals = "To map the uncharted territories of the world and ensure the sacred places of nature remain untouched by greed.";

        character9.location = "Often roaming the untamed frontiers, Tristan can occasionally be found at remote outposts trading tales or supplies.";

        character9.introductoryDialogue = "The land has much to teach us. What are you seeking in its vastness?";
        character9.attackLine = "You're in my territory now.";
        character9.equipment = "Reinforced Leather Armor (400 gold), Longbow of the Heartwood (600 gold), Quiver of Eagle Feathers (200 gold);";

        character9.specialPowers = "Beast Whisperer (can communicate with and understand animals), Tracker’s Instinct (finds and follows tracks effortlessly), Silent Strike (a stealth attack that rarely misses);";
        character9.requests = "Tristan is always in need of rare herbs for his poultices, materials for his gear, and rumors of undiscovered lands.";

        character9.favoriteEnemy = "Poachers and those who despoil the wild for sport or gain.";

        character9.enemyName = "Garret 'The Skinner' Malloy";
        character9.enemyDescription = "A notorious poacher whose name is cursed by every village and tribe, known for slaughtering beasts for their prized parts.";

        character9.killLine = "May the earth reclaim what you've taken.";

        character9.worldTitle = "The Boundless Expanse";
        character9.worldActualName = "Adventure 2";

        character9.worldStory = "In the whispering grasses of The Boundless Expanse, Tristan Hale once roamed free, until the night he stumbled upon a relic that ensnared him in a realm between here and the great beyond. " +
        "To walk the lands under the sky again, one must retrieve the five Stones of Passage, each hidden by the spirits of the land who test the worthiness of those who dare seek them. " +
        "As his apprentice, you must now follow the paths he once showed you, find the stones, and bring back the Pathfinder who has walked where few dare tread.";



        Character character10 = heroData.data[10];

        heroIdCount = heroIdCount + 1;
        character10.heroId = heroIdCount;
        character10.characterName = "Elara the Artisan";
        character10.age = 24; // A prodigy in her craft, known for her innovative designs.
        character10.era = "The Age of Renaissance";
        character10.cost = 1700; // The items she crafts are well worth the investment for adventurers and warriors.
        character10.characterClass = CharacterClass.Craftswoman;
        character10.symbol = "An anvil and a hammer crossed over a gear"; // Representing her mastery over both traditional blacksmithing and mechanical engineering.
        character10.health = 82; // Healthy and robust from working with heavy materials and enduring the heat of the forge.
        character10.strength = 13; // Strong from her craft, capable of wielding hammers and bending metal to her will.
        character10.dexterity = 16; // Nimble fingers for delicate work, essential for a master craftsperson.
        character10.intelligence = 17; // Smart and inventive, she's always thinking of ways to improve her creations.
        character10.wisdom = 12; // Practical and resourceful, she has a wealth of knowledge in her trade.
        character10.charisma = 14; // Approachable and well-liked in the community, her shop is a hub of activity and collaboration.
        character10.defensePower = 9; // Wears sturdy leather aprons and protective gear to shield herself from the hazards of her work.
        character10.speed = 11; // Quick to move around her workshop, always a step ahead of the bustling environment.
        character10.magicPower = 0; // While she doesn't wield magic herself, some of her creations are enchanted by mages.
        character10.criticalHitChance = 8; // Not often in combat, but when necessary, she knows how to make a strike count.
        character10.criticalHitDamage = 20; // Utilizes tools and environment to deal damage if threatened.
        character10.accuracy = 15; // Precision is key in crafting, and she applies the same principle in all her actions.
        character10.appearance = "Elara exudes warmth, her eyes alight with the glow of creation, her attire a testament to her trade with a hint of ingenuity.";

        character10.backstory = "Apprenticed to the forge at a young age, Elara quickly surpassed her mentors, combining ancient techniques with new discoveries to create works of both beauty and function.";

        character10.personality = "Creative, driven, and enthusiastic, Elara sees every challenge as an opportunity to innovate and improve.";

        character10.hobbiesAndInterests = "Beyond her craft, she enjoys studying ancient artifacts and experimenting with new materials to integrate into her work.";

        character10.moralAlignment = "lawful good"; // Believes in the honest labor of her craft and the positive impact of her work on the community.
        character10.flawsAndWeaknesses = "Her dedication to her craft can make her a bit single-minded, sometimes forgetting the world beyond her forge.";

        character10.strengthsAndPositiveTraits = "Ingenious with a knack for problem-solving, skilled hands, and a sharp mind for business.";

        character10.personalGoals = "To craft a masterpiece that will be remembered for ages, and to innovate in ways that benefit the world at large.";

        character10.location = "Busy in her workshop, amid the ringing of hammers and the hiss of quenched metal, or presenting her wares at the market.";

        character10.introductoryDialogue = "Welcome to my workshop, the birthplace of wonders! What can I forge for you today?";
        character10.attackLine = "Let's see how you fare against a blacksmith's mettle!";
        character10.equipment = "Artisan's Leather Apron (200 gold), Masterwork Tools (500 gold), Goggles of Precision (300 gold);";

        character10.specialPowers = "Master Craftsman (creates superior equipment), Reinforce (strengthens metal mid-battle), Ingenuity (improvises solutions with available resources);";
        character10.requests = "Elara is always in search of rare ores, forgotten blueprints, and stories of legendary items.";

        character10.favoriteEnemy = "Thieves and bandits who prey on the hardworking folk.";

        character10.enemyName = "Merrick the Metal Marauder";
        character10.enemyDescription = "A brigand known for raiding caravans of precious metals and extorting blacksmiths.";

        character10.killLine = "Your melting point has been reached.";

        character10.worldTitle = "The Forging Grounds";
        character10.worldActualName = "City 3";

        character10.worldStory = "The City's heart beats in rhythm with the pulse of Elara's forge. Here, in the bustling hub of creation known as The Forging Grounds, she honed her craft until fate grew jealous of her skill. A rival, coveting her arcane-infused metallurgy, struck her down not with blade but with a curse of smoldering ash. " +
        "Now, her essence is bound to her last and greatest unfinished work. To free her, one must gather the scattered Scrolls of Alloy, texts imbued with the knowledge of ancient smithing magic, each hidden within the vast city and guarded by envious artisans of lesser renown. " +
        "As Elara's chosen successor, take up the hammer and tongs, and rekindle the embers of her legacy. Forge anew the bonds of her spirit and metal, and awaken once more the heart of the forge.";



        Character character11 = heroData.data[11];

        heroIdCount = heroIdCount + 1;
        character11.heroId = heroIdCount;
        character11.characterName = "Nathaniel 'Compass' Redford";
        character11.age = 28; // An age where his charm is as developed as his sense of adventure.
        character11.era = "The Epoch of Discovery";
        character11.cost = 2000; // His guidance through uncharted territories is invaluable.
        character11.characterClass = CharacterClass.Explorer;
        character11.symbol = "A compass rose with a gleaming star at its center"; // Representing his love for exploration and guidance.
        character11.health = 88; // Sturdy from his travels and well-prepared for the rigors of the journey.
        character11.strength = 13; // Strong from trekking across diverse terrains.
        character11.dexterity = 16; // His hands are steady and his movements sure, be it in climbing or in combat.
        character11.intelligence = 15; // Knowledgeable in geography, history, and the many cultures he's encountered.
        character11.wisdom = 14; // His travels have imparted him with practical wisdom and a good understanding of the world.
        character11.charisma = 18; // Naturally charming, he can rally others with his vision and eloquence.
        character11.defensePower = 12; // Equipped with gear that is both protective and practical.
        character11.speed = 14; // Agile and quick, essential for an explorer.
        character11.magicPower = 0; // He finds magic in the unknown corners of the world rather than through spells.
        character11.criticalHitChance = 10; // Resourceful enough to capitalize on opportunities in a pinch.
        character11.criticalHitDamage = 26; // His attacks can be surprisingly effective when he needs them to be.
        character11.accuracy = 17; // Whether using a map or a weapon, his precision is impeccable.
        character11.appearance = "Nathaniel's demeanor is as open as the sky above, with attire that speaks of countless miles traveled.";

        character11.backstory = "Redford's thirst for adventure was kindled early by tales of legendary explorers. He's since dedicated his life to charting the uncharted and uncovering the mysteries of the world.";

        character11.personality = "Optimistic and resolute, Nathaniel faces challenges head-on, often with a smile. He believes there's no problem that can't be solved with a bit of ingenuity.";

        character11.hobbiesAndInterests = "He's an avid collector of rare maps, enjoys studying ancient ruins, and has a particular fondness for star navigation.";

        character11.moralAlignment = "neutral good"; // Nathaniel is guided by his own moral compass, which tends to point towards the greater good.
        character11.flawsAndWeaknesses = "His passion for discovery sometimes leads him to take unnecessary risks.";

        character11.strengthsAndPositiveTraits = "Exceptional navigational skills, a knack for diplomacy, and an undying sense of adventure.";

        character11.personalGoals = "To find the fabled 'Lost City of Stars,' which he believes will unite the past and present with its discoveries.";

        character11.location = "Currently between expeditions, he's likely planning his next adventure in a local tavern or pouring over scrolls in a dusty library.";

        character11.introductoryDialogue = "Nathaniel Redford at your service. They call me 'Compass' because, with me, you'll never lose your way. What destination do you have in mind?";
        character11.attackLine = "Let's chart a course for victory!";
        character11.equipment = "Voyager's Outfit (350 gold), Dual Scimitars 'Horizon's Edge' (450 gold), Astrolabe (250 gold);";

        character11.specialPowers = "Trailblazer (can find paths where others see none), Diplomatic Resolve (can defuse tense situations), Endurance of the Wanderer (resilient to environmental extremes);";
        character11.requests = "Nathaniel is on the lookout for companions who share his passion for exploration, as well as supplies for his next journey.";

        character11.favoriteEnemy = "Unscrupulous plunderers who take without understanding the true value of their finds.";

        character11.enemyName = "Marius 'The Vulture' Greaves";
        character11.enemyDescription = "A treasure hunter with no respect for history, leaving a trail of desecration in his wake.";

        character11.killLine = "May the winds carry you to a peaceful rest.";

        character11.worldTitle = "The Unbroken Horizon";
        character11.worldActualName = "Nature 3";

        character11.worldStory = "The Unbroken Horizon stretches beyond tales and maps where Nathaniel 'Compass' Redford sought the stars' secrets. Yet, in his quest, he found himself ensnared by the very stars he adored. Trapped in an astral convergence, only the Celestial Sextants—five ancient instruments scattered across the vast wilds—can chart a course for his return. " +
        "As his protege, you must navigate the wilds he once called home, gather the sextants, and align them under the constellation of The Wanderer. Only then will Nathaniel's spirit be guided back to the world he so loves to roam.";




        Character character12 = heroData.data[12];

        heroIdCount = heroIdCount + 1;
        character12.heroId = heroIdCount;
        character12.characterName = "Julian 'Diplomat' Maras";
        character12.age = 31; // The age where charisma meets experience.
        character12.era = "The Age of Alliances";
        character12.cost = 2500; // His ability to sway and negotiate is unparalleled.
        character12.characterClass = CharacterClass.Envoy;
        character12.symbol = "A silver-tongued serpent wrapped around a golden scepter"; // Symbolizing his persuasive nature and authority.
        character12.health = 80; // Fit from his travels between cities and courts.
        character12.strength = 10; // Has the strength of conviction more than physical might.
        character12.dexterity = 12; // Nimble in a social labyrinth and quick in a tight spot.
        character12.intelligence = 17; // Bright and shrewd, his mind is his greatest asset.
        character12.wisdom = 15; // Worldly and well-versed in the complexities of human nature.
        character12.charisma = 20; // His charm is almost tangible, a tool he uses to navigate tricky social waters.
        character12.defensePower = 9; // Not one for armor; he armors himself with words and wit.
        character12.speed = 13; // Moves with purpose and grace, a step ahead in conversation and action.
        character12.magicPower = 0; // Magic for him is in the art of rhetoric and the power of a well-placed word.
        character12.criticalHitChance = 8; // In the rare instances of conflict, he aims for a diplomatic resolution.
        character12.criticalHitDamage = 21; // His strikes are calculated and aimed to neutralize rather than harm.
        character12.accuracy = 16; // Whether in debate or with a dueling pistol, his aim is true.
        character12.appearance = "Julian's visage is as refined as his apparel, dressed not for battle but for the courts and council halls.";

        character12.backstory = "From a young age, Julian Maras was groomed for diplomacy, his natural charm honed to perfection in the halls of power. He became an envoy not only of his nation but of peace and prosperity.";

        character12.personality = "Charismatic and insightful, Julian thrives on the challenge of resolving conflicts with words alone.";

        character12.hobbiesAndInterests = "He fancies historical literature and enjoys the strategic intricacies of chess.";

        character12.moralAlignment = "lawful neutral"; // Julian believes in order and structure, serving the greater good through established norms and agreements.
        character12.flawsAndWeaknesses = "His reliance on diplomacy means he's often unprepared for treachery or brute force.";

        character12.strengthsAndPositiveTraits = "A master negotiator, an expert in customs and cultures, and possesses an influential presence.";

        character12.personalGoals = "To broker a treaty that will bring long-lasting peace to warring nations.";

        character12.location = "Typically found in the political heart of the capital, weaving through salons and soirees to secure alliances.";

        character12.introductoryDialogue = "Julian Maras, at your service. Peace is my profession; let us discuss terms, not war.";
        character12.attackLine = "Diplomacy has failed us, then?";
        character12.equipment = "Diplomatic Raiment (350 gold), Ceremonial Rapier (400 gold), Seal of Office (non-purchasable);";

        character12.specialPowers = "Voice of Reason (calms tense situations), Subtle Influence (sways opinions), Tactical Withdrawal (escapes from harm);";
        character12.requests = "Julian seeks rare tomes, artifacts of cultural significance, and intelligence on geopolitical climates.";

        character12.favoriteEnemy = "Warmongers and tyrants who disdain the art of diplomacy.";

        character12.enemyName = "General Kaine 'The Warhawk'";
        character12.enemyDescription = "A military leader who believes in supremacy through force and has little patience for negotiation.";

        character12.killLine = "May history remember you more kindly than you acted.";

        character12.worldTitle = "The Great Divide";
        character12.worldActualName = "City 2";

        character12.worldStory = "Apprentice, within the marble halls and velvet-draped chambers of The Great Divide, Julian 'Diplomat' Maras plied his trade, a bridge over turbulent waters. Yet a sinister plot spun its web, and in a grand betrayal at the peace summit, Julian was ensnared by an enchantment most foul. " +
        "Imprisoned within the very scepter he carried, his essence now lies fragmented within five crests of diplomacy, scattered across the realm. " +
        "To assemble the crests is to hold the key to his liberation. Your mission, borne of the need for peace, is to navigate the web of politics and hidden daggers. Retrieve the crests, and with them, restore the man who turns wars into whispers and enemies into allies.";




    Character character13 = heroData.data[13];

        heroIdCount = heroIdCount + 1;
        character13.heroId = heroIdCount;
        character13.characterName = "Sir Gareth the Vigilant";
        character13.age = 40; // A prime age for a knight seasoned by many campaigns.
        character13.era = "The Epoch of Heroes";
        character13.cost = 2800; // A knight of his renown and skill is worth a king's ransom.
        character13.characterClass = CharacterClass.Knight;
        character13.symbol = "A phoenix rising from flames upon a shield"; // Denoting rebirth through bravery and the trials of battle.
        character13.health = 100; // His vitality is as renowned as his valor.
        character13.strength = 17; // His might in combat is the stuff of legends.
        character13.dexterity = 12; // While encased in armor, his grace in battle is peerless.
        character13.intelligence = 14; // Battlefield tactics and scholarly wisdom mark his strategy.
        character13.wisdom = 16; // Experience has granted him foresight and understanding.
        character13.charisma = 15; // His presence inspires those around him to strive for greatness.
        character13.defensePower = 18; // Clad in armor forged by the realm's finest smiths, he is a bulwark against darkness.
        character13.speed = 10; // His speed is remarkable for one so heavily armored.
        character13.magicPower = 0; // He trusts the strength of his arm and the edge of his blade over sorcery.
        character13.criticalHitChance = 13; // His blows are delivered with precision honed over countless duels.
        character13.criticalHitDamage = 30; // When he finds a chink in armor or a lapse in an enemy's guard, his strike is devastating.
        character13.accuracy = 15; // Years of training ensure that his lance or sword rarely misses its mark.
        character13.appearance = "Sir Gareth's stern gaze betrays no fear, his posture as unyielding as the steel he wears.";

        character13.backstory = "Anointed by the High Order after a legendary stand against overwhelming odds, Sir Gareth's name became synonymous with courage and steadfastness.";

        character13.personality = "A man of honor and duty, Sir Gareth is stoic but not without a dry wit, and his heart is as warm as his homeland's hearths.";

        character13.hobbiesAndInterests = "In times of peace, he's an avid falconer and enjoys recounting tales of yore to young squires.";

        character13.moralAlignment = "lawful good"; // His code is unbreakable, his intentions pure and just.
        character13.flawsAndWeaknesses = "His unwavering adherence to chivalry can make him predictable to cunning foes.";

        character13.strengthsAndPositiveTraits = "Unmatched bravery, strategic genius, and a loyalty that never wavers.";

        character13.personalGoals = "To protect the realm from an ancient dragon prophesied to return in his lifetime.";

        character13.location = "Often found in the king's court or leading the charge on the battlefield against encroaching threats.";

        character13.introductoryDialogue = "I am Sir Gareth, the realm's shield. What cause brings you to my attention?";
        character13.attackLine = "For the glory of the realm!";
        character13.equipment = "Plate Armor of the Phoenix (1000 gold), The Lance of Light (750 gold), Shield of the Guardian (500 gold);";

        character13.specialPowers = "Dragon's Bane (imparts extra damage to mythical creatures), Guardian's Oath (protects those who fight alongside him), Rallying Cry (bolsters the morale of his allies);";
        character13.requests = "Sir Gareth seeks relics that will aid in the upcoming battle prophesied in ancient lore.";

        character13.favoriteEnemy = "Dragons and those who would use dark magic to oppress others.";

        character13.enemyName = "Malathor the Dreadwing";
        character13.enemyDescription = "The dragon of legend, whose shadow has long been cast over the kingdom, stirring in the depths of the Volcanic Wastes.";

        character13.killLine = "Rest now, beast, and let the land be free.";

        character13.worldTitle = "The Crucible of Fire";
        character13.worldActualName = "BattleRoyale 3";

        character13.worldStory = "Harken to me, apprentice, for the tale of Sir Gareth is one of unyielding courage. In the fiery pits of The Crucible of Fire, he met Malathor in battle. Yet as the dragon fell, it ensnared him in an ancient curse, trapping his soul within the molten rock. " +
        "To free Sir Gareth, you must forge the Five Sigils of Valor, each hidden by the dragon's acolytes across the scarred lands. Each sigil embodies virtues a true hero must possess. " +
        "Gather these emblems, apprentice, and prove your heart. Face the trials of flame and shadow, for only through such tribulations will Sir Gareth's chains be broken, and his valor join our cause once more.";



        Character character14 = heroData.data[14];

        heroIdCount = heroIdCount + 1;
        character14.heroId = heroIdCount;
        character14.characterName = "Bromir Stoneheart";
        character14.age = 157; // Middle-aged for a dwarf, seasoned yet still full of fervor.
        character14.era = "The Deep Delve";
        character14.cost = 2700; // His legendary prowess in battle and knowledge of the earth's secrets do not come cheap.
        character14.characterClass = CharacterClass.Warrior;
        character14.symbol = "A mountain with a heart of fire"; // Emblematic of his deep connection to the earth and his unyielding spirit.
        character14.health = 120; // Stout and durable, he's built like the bedrock he hails from.
        character14.strength = 18; // His muscles are as hard as the ores he's mined.
        character14.dexterity = 13; // Surprisingly agile, his hands are as sure as his footing in the caverns.
        character14.intelligence = 14; // Wise in the lore of stone and metal.
        character14.wisdom = 16; // His life's trials have taught him well.
        character14.charisma = 12; // His gruff exterior belies a warm heart that can inspire his kin.
        character14.defensePower = 17; // Clad in armor forged from the strongest alloys beneath the mountains.
        character14.speed = 11; // His steps are deliberate and unrelenting.
        character14.magicPower = 0; // He trusts the might of his arm and the heft of his axe.
        character14.criticalHitChance = 14; // Known for striking at the very core of his enemies' weaknesses.
        character14.criticalHitDamage = 32; // When he hits, the earth itself feels it.
        character14.accuracy = 15; // His eye for detail ensures his blows land true.
        character14.appearance = "Bromir's visage is etched with the solemnity of the deep places of the world, his build as imposing as the ancient peaks.";

        character14.backstory = "A descendant of the Stoneheart clan, Bromir's name is carved in the halls of his ancestors for his deeds against the deep horrors that threatened his people.";

        character14.personality = "Gruff but honorable, Bromir's laughter is a rumble from the deep, and his loyalty is as solid as the rock he's sworn to protect.";

        character14.hobbiesAndInterests = "When not in battle, he's smithing—crafting weapons of renown. He also harbors a love for gem-cutting, appreciating their natural beauty.";

        character14.moralAlignment = "lawful good"; // His word is as strong as his hammer, and he stands firm in his principles.
        character14.flawsAndWeaknesses = "His steadfast nature can make him stubborn, resistant to change and new ideas.";

        character14.strengthsAndPositiveTraits = "Unbreakable will, unmatched strength, and a deep understanding of the earth.";

character14.personalGoals = "To recover the lost Hammer of his forefathers, said to have been crafted in the heart of a now-dormant volcano.";

        character14.location = "Likely to be found deep within the ancestral forges of his clan or at the forefront of a battle against subterranean foes.";

        character14.introductoryDialogue = "Bromir Stoneheart stands before ye. Speak your purpose, for time is precious as gold here.";
        character14.attackLine = "For the Stoneheart clan!";
        character14.equipment = "Dwarven Plate Armor (950 gold), Engraved Battle Axe (650 gold), Ancestral Shield (600 gold);";

        character14.specialPowers = "Stonewarden (becomes near immovable), Earthshaker Strike (delivers a ground-splitting blow), Molten Forge (reignites his weapons in battle);";
        character14.requests = "Bromir seeks rare metals, ancient relics of his people, and news of geological anomalies.";

        character14.favoriteEnemy = "The goblin kin and dark creatures that crawl from the world's underbelly.";

character14.enemyName = "Skorveld the Pit Master";
        character14.enemyDescription = "A dark sorcerer who delves too greedily into the forbidden arts, seeking to enslave those who dwell in the depths.";

        character14.killLine = "Back to the shadows with ye!";

character14.worldTitle = "The Molten Halls";
        character14.worldActualName = "Dungeon 2";

        character14.worldStory = "Gather round, for the saga of Bromir Stoneheart is one of fire and iron. Deep in the heart of The Molten Halls, he battled Skorveld, the Pit Master. Their duel was fierce, shaking the very foundations of the earth. But treachery was afoot; Skorveld ensnared Bromir in an arcane trap, binding him in chains unyielding as the ore in which he was encased. " +
        "Five enchanted ingots are needed to forge the key to his prison—a key that can withstand the heat of Skorveld's sorcery. Each ingot is guarded by the sorcerer's minions, deep within the lava-flooded chambers. " +
        "As my apprentice, your heart must be steadfast and your hammer ready. Seek out these ingots, best the guardians of the flame, and free Bromir Stoneheart. His might and mettle are vital if we are to quell the rising darkness.";





        Character character15 = heroData.data[15];

        heroIdCount = heroIdCount + 1;
        character15.heroId = heroIdCount;
        character15.characterName = "Lia 'Swiftwind' Eversong";
        character15.age = 22; // Young and sprightly, with the world as her oyster.
        character15.era = "The Age of Exploration";
        character15.cost = 1900; // Her scouting services are invaluable for any expedition.
        character15.characterClass = CharacterClass.Scout;
        character15.symbol = "A swift horse against a backdrop of a rising sun"; // Emblematic of her love for exploration and new beginnings.
        character15.health = 85; // Lithe and athletic, her endurance is born from a life on the move.
        character15.strength = 11; // She relies on her agility more than force.
        character15.dexterity = 18; // Graceful and light-footed, she navigates the landscape with ease.
        character15.intelligence = 14; // Clever and resourceful, essential traits for any scout.
        character15.wisdom = 12; // Intuitive and insightful, she has a natural talent for reading the environment.
        character15.charisma = 15; // Her youthful charm and fervor are infectious.
        character15.defensePower = 10; // She wears gear that allows for swift movement and flexibility.
        character15.speed = 17; // Her quickness is her best defense, able to dart away from danger with alacrity.
        character15.magicPower = 0; // Her magic lies in her unmatched skill with a bow and arrow.
        character15.criticalHitChance = 16; // Adept at finding the weak spots in an enemy's armor or strategy.
        character15.criticalHitDamage = 24; // When she strikes, it's with precision and intent.
        character15.accuracy = 19; // With a bow in hand, her aim is as true as the swiftest wind.
        character15.appearance = "Lia's gaze holds the promise of adventure, her attire practical and suited for a life spent traversing the wilds.";

        character15.backstory = "Raised on the edge of the Whispering Woodlands, Lia learned to track, hunt, and survive, singing songs of the lands she roamed and the stars that guided her.";

        character15.personality = "Curious and vivacious, Lia sees each day as a new page in her story, ready to be filled with tales of wonder and excitement.";

        character15.hobbiesAndInterests = "Lia has a passion for cartography and folklore, often sketching maps and composing ballads of her travels.";

        character15.moralAlignment = "chaotic good"; // While she may not always follow the rules, her heart is in the right place.
        character15.flawsAndWeaknesses = "Her wanderlust sometimes leads her astray, and her trust in the good in others can be a vulnerability.";

        character15.strengthsAndPositiveTraits = "Peerless archery skills, a knack for survival, and an unquenchable zest for life.";

character15.personalGoals = "To map the uncharted lands beyond the known realms and to have her name sung in the ballads of future generations.";

        character15.location = "Often found at the outskirts of civilization, where the map's edges blur into legend.";

        character15.introductoryDialogue = "They call me Swiftwind, for I chase the horizon. What trail do you seek to follow today?";
        character15.attackLine = "Aim true, shoot straight!";
        character15.equipment = "Explorer's Garb (300 gold), Longbow of the Whispering Wind (550 gold), Quiver of the Seeking Arrows (250 gold);";

        character15.specialPowers = "Windrider's Pace (increases speed and agility), Hawk's Eye (heightens senses for tracking), Arrow of the True Path (an unerring shot that always finds its mark);";
        character15.requests = "Lia is ever in search of rare feathers for her arrows, stories of hidden places, and exotic spices from distant lands.";

character15.favoriteEnemy = "Bandits and brigands who prey on the unwary on the less-traveled roads.";

character15.enemyName = "Ravik the Pathfinder's Bane";
        character15.enemyDescription = "A former explorer turned bandit lord, who now sees travelers and scouts as nothing more than prey for his marauding.";

character15.killLine = "The wind carries you to your final rest.";

character15.worldTitle = "The Verdant Frontier";
        character15.worldActualName = "Nature 1";

        character15.worldStory = "Listen well, apprentice, for the tale of Lia 'Swiftwind' Eversong is as wild as the lands she roams. In the Verdant Frontier, where the earth speaks and the winds whisper secrets, she followed a song of ancient power. It led her to an artifact of old, a relic which held the echoes of the earth's melody. " +
        "But the song was a snare, and Lia found herself trapped in an eternal dance with the spirit of the frontier. " +
        "To release her, you must gather the Five Echoes, ethereal remnants of the earth's song, each guarded by spirits of the wilds that do not take kindly to trespassers. " +
        "Venture forth, apprentice, with a light step and a keen ear. Reclaim the echoes from the keepers of the frontier, and bring back the Swiftwind whose songs of freedom must not be left unsung.";




    Character character16 = heroData.data[16];

        heroIdCount = heroIdCount + 1;
        character16.heroId = heroIdCount;
        character16.characterName = "Sir Alden the Guardian";
        character16.age = 34; // In the prime of his life, a beacon of chivalry and duty.
        character16.era = "The Age of Legends";
        character16.cost = 3000; // His oath to protect the realm is as valuable as the finest treasures.
        character16.characterClass = CharacterClass.Paladin;
        character16.symbol = "A shield emblazoned with a green, flourishing tree"; // Symbolizing life, protection, and his role as a nurturer of peace.
        character16.health = 110; // His resolve makes him hardier than most, a stalwart in the face of darkness.
        character16.strength = 16; // His arm is strong, wielding weapons that are the bane of evil.
        character16.dexterity = 13; // His training has granted him agility in armor, moving with a grace that belies its weight.
        character16.intelligence = 12; // Well-read and wise in the lore of the land.
        character16.wisdom = 15; // His judgment is sound, his decisions measured.
        character16.charisma = 17; // He inspires those around him to acts of greatness.
        character16.defensePower = 19; // His armor is as much a part of him as the very breath he takes, forged for both defense and ceremony.
        character16.speed = 11; // His pace is unyielding, advancing with the inevitability of the rising dawn.
        character16.magicPower = 8; // His is a divine magic, granted by his unshakeable faith and righteous cause.
        character16.criticalHitChance = 14; // His strikes are calculated, intended to end battles with a single, precise blow.
        character16.criticalHitDamage = 26; // His sword carries the weight of his commitment, cleaving through deception and guile.
        character16.accuracy = 14; // His eyes see true, and his hand follows, whether in striking down foes or in offering aid.
        character16.appearance = "Sir Alden's presence is commanding, his armor a testament to his vows, gleaming under the sun or moon alike.";

        character16.backstory = "Raised within the hallowed halls of the Order of the Verdant Guardians, Sir Alden took to the tenets of protection and justice as naturally as he breathed.";

        character16.personality = "Compassionate and brave, he approaches every situation with a level head and a warm heart.";

        character16.hobbiesAndInterests = "A student of ancient texts and a gardener of rare plants, he finds peace in the simple act of nurturing life.";

        character16.moralAlignment = "lawful good"; // His moral compass is unerring, his convictions are unwavering.
        character16.flawsAndWeaknesses = "His dedication to his vows can make him rigid, his belief in the good of people, a potential blind spot.";

        character16.strengthsAndPositiveTraits = "Indomitable spirit, a fierce protector, and a beacon of hope.";

character16.personalGoals = "To vanquish a growing evil that threatens to engulf the lands in shadow and despair.";

        character16.location = "Likely found patrolling the borders of the kingdom or assisting in the healing houses of the sick and injured.";

        character16.introductoryDialogue = "I am Sir Alden, sworn to the service of those in need. How may my sword and shield serve you this day?";
        character16.attackLine = "By the light, be cleansed!";
        character16.equipment = "Enchanted Plate Armor (1200 gold), Sword of the Protectorate (800 gold), Crested Heater Shield (500 gold);";

        character16.specialPowers = "Lightbringer's Touch (heals the wounded), Anathema's Bane (turns back dark forces), Shield of the Valiant (creates a protective barrier);";
        character16.requests = "Sir Alden seeks holy relics, information on ancient prophecies, and allies in the coming battle against darkness.";

        character16.favoriteEnemy = "Necromancers and purveyors of the dark arts.";

character16.enemyName = "Morcar the Soulless";
        character16.enemyDescription = "A fallen knight turned dark sorcerer, seeking to usurp the kingdom with his shadowed legions.";

        character16.killLine = "May you find redemption in the light.";

character16.worldTitle = "The Shattered Battleground";
        character16.worldActualName = "Knights 2";

        character16.worldStory = "Apprentice, bear witness to the valor of Sir Alden the Guardian. In the Shattered Battleground, where once brothers in arms clashed in a war of manipulation, Sir Alden faced Morcar, his once-comrade. As Morcar fell, his spiteful curse took hold, trapping Sir Alden in a prison of shadows. " +
        "Five Shards of Dawn are required to pierce the veil of darkness and free him. Each shard is encased in the heart of the battleground, guarded by the very phantoms Sir Alden swore to vanquish. " +
        "Brave the haunted fields, retrieve the Shards of Dawn, and lift the shadow from Sir Alden, for his blade and shield are indispensable if the light is to triumph over the encroaching darkness.";






    Character character17 = heroData.data[17];

        heroIdCount = heroIdCount + 1;
        character17.characterName = "Evelyn 'Trailblazer' Hawke";
        character17.age = 29; // Prime of her life, brimming with curiosity and courage.
        character17.era = "The Era of Mysteries";
        character17.cost = 2200; // Her expertise in recovering lost artifacts is priceless.
        character17.characterClass = CharacterClass.Explorer;
        character17.symbol = "A golden compass overlaid on an ancient scroll"; // Representing her quest for knowledge and navigation through the unknown.
        character17.health = 90; // Toughened by her many expeditions.
        character17.strength = 12; // More reliant on skill than brute strength.
        character17.dexterity = 17; // Agile and precise, crucial for avoiding traps and dangers in ancient ruins.
        character17.intelligence = 18; // Exceptionally clever, with an academic's mind and a field agent's savvy.
        character17.wisdom = 15; // Prudent and reflective, aware of the weight of history.
        character17.charisma = 14; // Engaging and capable, she can rally a team or charm a local guide.
        character17.defensePower = 11; // Wears gear that balances protection with mobility.
        character17.speed = 15; // Quick and light on her feet, essential for navigating treacherous terrains.
        character17.magicPower = 0; // Finds her magic in the secrets of the past, not in spells.
        character17.criticalHitChance = 9; // Opportunistic, taking chances when they arise.
        character17.criticalHitDamage = 25; // Strikes vital points with precision when necessary.
        character17.accuracy = 16; // Her findings are meticulous, and so is her aim with a throwing knife.
        character17.appearance = "Evelyn stands ready for whatever the untamed wilds may throw her way, her eyes alight with the thrill of discovery.";

        character17.backstory = "Born to a family of scholars, Evelyn 'Trailblazer' Hawke found her calling in the field, deciphering riddles of the old world and bringing their treasures back to light.";
        character17.personality = "Evelyn is fearless, driven by an insatiable thirst for adventure and understanding, tempered with a quick wit and sharper intellect.";
        character17.hobbiesAndInterests = "She spends her downtime poring over ancient texts or honing her survival skills in the wilds.";
        character17.moralAlignment = "chaotic good"; // She operates on instinct, driven by a desire to do good, even if it means bending the rules.
        character17.flawsAndWeaknesses = "Her curiosity can lead her into danger, and she sometimes acts before fully considering the consequences.";
        character17.strengthsAndPositiveTraits = "Resourceful, knowledgeable in ancient cultures, and an adept problem solver.";
        character17.personalGoals = "To discover an artifact that will redefine history and shed light on a forgotten era.";
        character17.location = "Typically found at the brink of a new discovery, her boots muddy from her latest venture into the unknown.";
        character17.introductoryDialogue = "Evelyn Hawke, at your service. There's no relic too hidden, no mystery too deep.";
        character17.attackLine = "Here's a little trick I picked up in the tombs!";
        character17.equipment = "Reinforced Explorer's Outfit (350 gold), Well-Worn Whip (250 gold), Satchel of Exploration (300 gold);";
        character17.specialPowers = "Glyph Reading (deciphers ancient scripts), Trap Sense (detects and disarms traps), Survivalist's Endurance (sustains less damage and recovers quickly);";
        character17.requests = "Evelyn seeks forgotten maps, rare manuscripts, and the promise of adventure in uncharted territories.";
        character17.favoriteEnemy = "Tomb raiders and artifact smugglers.";
        character17.enemyName = "Dominic 'Gravewalker' Graves";
        character17.enemyDescription = "A notorious plunderer of sacred sites, his greed only matched by his ruthlessness.";
        character17.killLine = "May you find the peace in death that you denied in life.";
        character17.worldTitle = "The Lost Vale";
        character17.worldActualName = "Adventure 4";
        character17.worldStory = "Apprentice, the legend of Evelyn Hawke is one not soon forgotten. Within the depths of The Lost Vale, she sought the Whispering Idol, an artifact said to speak truths long silenced. But the Vale had its own guardians, and in her moment of triumph, the Idol's curse took hold, casting her spirit into the very stone she so dearly sought. " +
        "Five Echo Crystals, resonating with the whispers of the past, are scattered across the Vale, guarded by creatures twisted by the Idol's magic. " +
        "Your task is to retrieve these crystals, harmonize their frequencies, and shatter the stony silence that has befallen our dear Evelyn. Her expertise, her bravado, are key in our ongoing quest to unearth the world's secrets; we must not fail her now.";





        //Character character18 = heroData.data[18];

        //heroIdCount = heroIdCount + 1;
        //character18.heroId = heroIdCount;
        //character18.characterName = "Oliver 'The Crafty' Thorne";
        //character18.age = 48; // His eyes twinkle with wisdom and a hint of mischief.
        //character18.era = "The Age of Prosperity";
        //character18.cost = 1500; // For magical trinkets and a warm conversation.
        //character18.characterClass = CharacterClass.Alchemist;
        //character18.symbol = "A bubbling potion vial over an open flame";
        //character18.health = 70; // He’s no warrior, but years of handling volatile concoctions have made him resilient.
        //character18.strength = 8; // His strength lies in his mind and mastery over alchemical mysteries.
        //character18.dexterity = 14; // Nimble hands that work with delicate ingredients and precise measurements.
        //character18.intelligence = 17; // A brilliant mind for formulas and the alchemical arts.
        //character18.wisdom = 15; // Old tales and recipes are tucked away in his impressive memory.
        //character18.charisma = 16; // His warm demeanor and wise words draw customers from far and wide.
        //character18.defensePower = 6; // His defense is his cunning and an array of protective potions.
        //character18.speed = 10; // Quick when he needs to be, especially when a reaction goes awry.
        //character18.magicPower = 13; // His potions can mimic the effects of powerful spells.
        //character18.criticalHitChance = 5; // Combat isn’t his forte, but he can hold his own if pressed.
        //character18.criticalHitDamage = 10; // Prefers to avoid fights, but his potions pack a punch.
        //character18.accuracy = 12; // Precision is key in his craft, less so in combat.
        //character18.appearance = "Oliver's clean-shaven head is a striking contrast to his elaborate mustache, both well-groomed and as much a signature as his handcrafted wares.";

        //character18.backstory = "From humble beginnings, Oliver turned his natural curiosity into a thriving shop, serving adventurers and scholars alike.";
        //character18.personality = "Cheerful and gregarious, Oliver loves a good puzzle or tale as much as he does creating his famed potions.";
        //character18.hobbiesAndInterests = "Collecting rare ingredients and oddities, he's always tinkering with new recipes or reading up on ancient alchemical lore.";
        //character18.moralAlignment = "neutral good"; // He serves the common good, with a slight penchant for bending the rules if it means helping others.
        //character18.flawsAndWeaknesses = "His curiosity can sometimes lead to explosive results, quite literally.";
        //character18.strengthsAndPositiveTraits = "Inventive, knowledgeable, with a hearty dose of optimism.";
        //character18.personalGoals = "To create a potion that grants true happiness, not just the illusion of it.";
        //character18.location = "Behind the counter of his cluttered yet cozy shop, filled with the scents of spices and the gentle bubbling of potions.";
        //character18.introductoryDialogue = "Welcome to Thorne's Elixirs and Enchantments! Oliver's the name, and magic's my game.";
        //character18.attackLine = "Let’s mix things up a bit!";
        //character18.equipment = "Alchemist’s Apron (200 gold), Assortment of Vials (300 gold), Enchanted Pestle and Mortar (250 gold);";
        //character18.specialPowers = "Potion of Clarity (enhances vision and insight), Elixir of Mending (heals wounds), Smoke Screen (creates a quick escape);";
        //character18.requests = "Rare herbs, unique artifacts, and whispers of forgotten alchemical rites.";
        //character18.favoriteEnemy = "Unscrupulous potion peddlers and charlatans.";
        //character18.enemyName = "Morgar the Maleficent";
        //character18.enemyDescription = "A devious alchemist who turned his talents to dark purposes, threatening the balance of the local commerce and safety.";
        //character18.killLine = "May your spirit find the solace your actions never did.";
        //character18.worldTitle = "The Enchanted Market";
        //character18.worldActualName = "City 1";
        //character18.worldStory = "In the heart of The Enchanted Market, amidst the chatter of bargain-seekers and the clink of coin, Oliver 'The Crafty' Thorne concocted wonders. But his success drew the ire of Morgar, who ensnared Oliver in an enchanted mirror, trapping him within a reflection of his own shop. " +
        //"Five Elements of the Prime Elixir, each tucked away in secret corners of the market, hold the key to his release. They are coveted by rival alchemists who'd rather Oliver remain on the other side of the glass. " +
        //"Your quest is clear, apprentice. Procure the elements, brew the Prime Elixir, and shatter the mirrored prison. We need Oliver's talents for a challenge that brews on the horizon, and time is of the essence.";


        Character character18 = heroData.data[18];

        heroIdCount = heroIdCount + 1;
        character18.characterName = "Lia 'Nimbleleaf' Greenwillow";
        character18.age = 24;
        character18.era = "Era of Discovery";
        character18.cost = 8000;
        character18.characterClass = CharacterClass.Scout;
        character18.symbol = "A swift arrow over a field of green";
        character18.health = 90; // Light on her feet, she avoids harm's way.
        character18.strength = 14; // Her strength lies in agility, not brute force.
        character18.dexterity = 26; // Quick and precise, she moves like the wind.
        character18.intelligence = 22; // Street-smart and shrewd, a survivalist.
        character18.wisdom = 18; // Her experiences have taught her well.
        character18.charisma = 20; // Her youthful vigor and charm are infectious.
        character18.defensePower = 10; // Prefers evasion over armor.
        character18.speed = 28; // Among the fastest of her kind.
        character18.magicPower = 7; // Has a touch of the mystic arts for stealth and healing.
        character18.criticalHitChance = 20;
        character18.criticalHitDamage = 30;
        character18.accuracy = 25; // Rarely misses her target.
        character18.appearance = "Lia's deep, piercing eyes hold the secret paths of the forests she roams.";
                 
        character18.backstory = "Raised in the outskirts, Lia learned the secrets of the woodlands from her ranger father.";
        character18.personality = "Cheerful and resourceful, with an insatiable curiosity for the unknown.";
        character18.hobbiesAndInterests = "Mapping uncharted territories, collecting rare herbs.";
        character18.moralAlignment = "Neutral good";
        character18.flawsAndWeaknesses = "Sometimes too trusting of strangers, overly fond of rare trinkets.";
        character18.strengthsAndPositiveTraits = "Exceptional pathfinder, unparalleled marksman, empathic to nature.";
        character18.personalGoals = "To chart the most secretive paths and make the unknown known.";
        character18.location = "The untamed wilderness or perched high in a treetop lookout.";
        character18.introductoryDialogue = "The wilds hold secrets you couldn’t imagine. Shall we explore?";
        character18.attackLine = "Let my aim be true.";
        character18.equipment = "Recurve bow (3500 gold), leather armor (1500 gold), herbalist's pouch (500 gold)";
        character18.specialPowers = "Camouflage (melds with nature), Eagle Eye (sees great distances), Whisperwind (moves silently)";
        character18.requests = "Seeking rare seeds, maps to lost cities.";
        character18.favoriteEnemy = "Destroyers of nature, such as poachers and defilers.";
        character18.enemyName = "Gorak 'The Defiler' Stonecut";
        character18.enemyDescription = "A notorious land baron known for ravaging forests for profit";
        character18.killLine = "For the trees, for the breeze, for the wild!";
        character18.worldTitle = "The Uncharted Wilds";
        character18.worldActualName = "Nature";
        character18.worldStory = "Venture into the heart of Nature, where Lia 'Nimbleleaf' Greenwillow thrives. " +
        "Boundless forests and ancient ruins beckon, with mysteries shrouded in foliaged canopies. " +
        "Here, allies are found among the treetops and creatures of the glade. With Lia as a guide, the wilderness becomes an ally against encroaching darkness.";


        Character character19 = heroData.data[19];

        heroIdCount = heroIdCount + 1;
        character19.heroId = heroIdCount;
        character19.characterName = "Thane Kael Oathkeeper";
        character19.age = 45;
        character19.era = "The Sundered Realms";
        character19.cost = 3200;
        character19.characterClass = CharacterClass.WarriorMage;
        character19.symbol = "A wolf's head superimposed on a pair of crossed swords";
        character19.health = 115;
        character19.strength = 17;
        character19.dexterity = 14;
        character19.intelligence = 13;
        character19.wisdom = 15;
        character19.charisma = 13;
        character19.defensePower = 18;
        character19.speed = 12;
        character19.magicPower = 10;
        character19.criticalHitChance = 15;
        character19.criticalHitDamage = 27;
        character19.accuracy = 14;
        character19.appearance = "Thane Kael is a sight to behold, his body adorned with the runes of his people, eyes reflecting a soul touched by magic.";

        character19.backstory = "Kael's lineage is rich with the blood of kings and shamans, and he was destined to blend the might of the former with the wisdom of the latter.";
        character19.personality = "He carries a solemn dignity, yet the fire of the warrior-poet burns in his heart, compelling him to protect his land.";
        character19.hobbiesAndInterests = "When not in battle, Kael is a lorekeeper, chronicling the tales of his ancestors and their ancient magics.";
        character19.moralAlignment = "lawful neutral";
        character19.flawsAndWeaknesses = "His honor-bound duty sometimes blinds him to the complexities of a situation.";
        character19.strengthsAndPositiveTraits = "A leader by birth, a warrior by choice, and a mage by gift.";
        character19.personalGoals = "To unite the sundered clans under a banner of peace and to rebuff the encroaching darkness threatening his realm.";
        character19.location = "Last seen at the edge of the known world, where the realms are thin and the ancient magics still roam free.";
        character19.introductoryDialogue = "I am Thane Kael of the Oathkeepers. The weight of my ancestors guides my blade and my spells.";
        character19.attackLine = "By the old blood, fall!";
        character19.equipment = "Runic Battle Armor (1300 gold), Greatsword of Ancestors (950 gold), Arcane War Horn (450 gold);";
        character19.specialPowers = "Ancestral Fury (enhances physical abilities), Spellbreaker (counters enemy magic), Rune of Warding (protects allies);";
        character19.requests = "Kael seeks forgotten relics, wisdom from other realms, and allies in his quest against the dark.";
        character19.favoriteEnemy = "Sorcerers who corrupt the ancient ways and foes who would sow discord among the clans.";
        character19.enemyName = "Mordok the Defiler";
        character19.enemyDescription = "A dark sorcerer seeking to usurp the ancient powers for his own nefarious purposes.";
        character19.killLine = "Be cleansed by the old magics.";
        character19.worldTitle = "The Fractured Highlands";
        character19.worldActualName = "Vikings 1";
        character19.worldStory = "The Fractured Highlands, a land where each stone tells a story and the wind carries the echoes of spells long past, is Kael's homeland. A malevolent force, known as The Blight, emerged from the rifts tearing at the realm's fabric. In his bravest stand, Kael managed to seal one rift, but not without cost. His spirit was sundered, scattered across the highlands in five sacred Runestones. As Kael's chosen apprentice, you must brave the whispers of the rifts, gather the Runestones, and restore Thane Kael Oathkeeper to his full might, for he is the key to mending the sundered lands.";


        Character character20 = heroData.data[20];

        heroIdCount = heroIdCount + 1;
        character20.heroId = heroIdCount;
        character20.characterName = "Marcus Valeran";
        character20.age = 38;
        character20.era = "The Age of Kings";
        character20.cost = 3100;
        character20.characterClass = CharacterClass.Knight;
        character20.symbol = "A stoic lion rampant on a field of stars";
        character20.health = 115;
        character20.strength = 18;
        character20.dexterity = 12;
        character20.intelligence = 14;
        character20.wisdom = 15;
        character20.charisma = 13;
        character20.defensePower = 20;
        character20.speed = 10;
        character20.magicPower = 5;
        character20.criticalHitChance = 15;
        character20.criticalHitDamage = 28;
        character20.accuracy = 14;
        character20.appearance = "Marcus Valeran stands as the very embodiment of the knightly virtues, his armor polished and his gaze determined.";

        character20.backstory = "A noble by birth and a warrior by choice, Marcus has led many charges into the heart of darkness to bring light to his realm.";
        character20.personality = "Commanding yet fair, Marcus is both a tactician and a warrior, as wise in counsel as he is fierce in battle.";
        character20.hobbiesAndInterests = "A collector of historic weaponry, he is also a patron of the arts, believing in the preservation of beauty and culture.";
        character20.moralAlignment = "lawful good";
        character20.flawsAndWeaknesses = "His sense of duty can sometimes overshadow personal needs, and his adherence to code can be exploited.";
        character20.strengthsAndPositiveTraits = "Strategic prowess, unshakeable courage, and a natural leader.";
        character20.personalGoals = "To secure a lasting peace for the kingdom and safeguard it for future generations.";
        character20.location = "In the war room or on the training grounds, preparing for the defense of the kingdom.";
        character20.introductoryDialogue = "I am Marcus Valeran, defender of the realm. What brings you to my hall?";
        character20.attackLine = "For honor and glory!";
        character20.equipment = "Valerian Steel Armor (1100 gold), Broadsword of the Order (850 gold), Shield of the Crest (450 gold);";
        character20.specialPowers = "Strategist’s Insight (anticipates enemy tactics), Lion’s Roar (intimidates foes), Paladin’s Aura (bolsters allies' defenses);";
        character20.requests = "Seeks relics of his ancestors, intelligence on emerging threats, and rare tomes of knightly wisdom.";
        character20.favoriteEnemy = "Usurpers and invaders who threaten the peace of the land.";
        character20.enemyName = "Voss the Conqueror";
        character20.enemyDescription = "A warlord who respects no borders and desires only to expand his dominion through blood and iron.";
        character20.killLine = "May your ambitions perish with you.";
        character20.worldTitle = "The Battlements Eternal";
        character20.worldActualName = "Knights 3";
        character20.worldStory = "The Battlements Eternal, where every stone is steeped in the blood of heroes, are Marcus's domain. Here he faced Voss, turning the tide of an invasion that would've seen the kingdom fall. But in his moment of triumph, a cursed blade caught him unawares, trapping his essence in the very walls he defended. " +
        "To retrieve Marcus, seek the Five Sigils of Sovereignty, each ensconced in a tower of the battlements, each guarded by Voss's lingering lieutenants. " +
        "Assemble the sigils, and call forth Marcus from the stone, for his blade and his wisdom are indispensable in the shadowy war that now looms.";

        Character character21 = heroData.data[21];

        heroIdCount = heroIdCount + 1;
        character21.heroId = heroIdCount;
        character21.characterName = "Aeliana Whisperwind";
        character21.age = 27;
        character21.era = "The Veiled Epoch";
        character21.cost = 2100;
        character21.characterClass = CharacterClass.Ranger;
        character21.symbol = "A silver hawk in flight over a silent forest";
        character21.health = 95;
        character21.strength = 12;
        character21.dexterity = 18;
        character21.intelligence = 15;
        character21.wisdom = 14;
        character21.charisma = 13;
        character21.defensePower = 12;
        character21.speed = 16;
        character21.magicPower = 7;
        character21.criticalHitChance = 15;
        character21.criticalHitDamage = 26;
        character21.accuracy = 18;
        character21.appearance = "With keen eyes set and an aura of serene focus, Aeliana surveys her surroundings, ever vigilant.";

        character21.backstory = "Raised in the seclusion of the Glimmerwood, Aeliana learned the language of the wind and the wisdom of the woods.";
        character21.personality = "She's calm and introspective, yet when action is called for, her decisiveness is unmatched.";
        character21.hobbiesAndInterests = "Tracking, archery, and communing with nature's spirits are her solace and strength.";
        character21.moralAlignment = "neutral good";
        character21.flawsAndWeaknesses = "Her solitary nature means she often carries burdens alone, reluctant to seek help.";
        character21.strengthsAndPositiveTraits = "Unrivaled archery skills, a profound connection with nature, and an uncanny ability to read the wind.";
        character21.personalGoals = "To protect the Glimmerwood from encroaching darkness that seeks to silence its song.";
        character21.location = "Roaming the shadowed paths of her home forest or perched in the bow of an ancient tree.";
        character21.introductoryDialogue = "The forest whispers its secrets. What brings you to seek its truths?";
        character21.attackLine = "Let the silent arrows fly!";
        character21.equipment = "Leather Armor of the Warden (850 gold), Bow of the Whispering Thicket (700 gold), Quiver of the Wind's Flight (400 gold);";
        character21.specialPowers = "Windwalker's Grace (enhances stealth and movement), Spirit Arrow (ethereal arrows that seek their targets), Nature's Resonance (attunes with wildlife for assistance);";
        character21.requests = "Sacred seeds, rare feathers for fletching, and the knowledge of ancient, forgotten paths.";
        character21.favoriteEnemy = "Dark sorcerers and corrupters of the natural world.";
        character21.enemyName = "Fenrik the Shadebringer";
        character21.enemyDescription = "A warlock who wields shadow magic to twist the forest to his will, aiming to extend his reach over all the wilds.";
        character21.killLine = "Return to the shadows!";
        character21.worldTitle = "The Echoing Wilds";
        character21.worldActualName = "Nature 2";
        character21.worldStory = "The Echoing Wilds are alive with memory and song, and it was here Aeliana became its guardian. Her confrontation with Fenrik the Shadebringer saw her victorious but at a grave cost. Bound by his dying curse, her spirit was scattered amongst the leaves and shadows of the Wilds. " +
        "To restore her, seek the five Relics of the Forest's Heart, each hidden by her kin for such a dire time. Brave the whispers and the shifting paths to bring back Aeliana, for her vigilance shields the realm from darkness both ancient and eager.";






        Character character22 = heroData.data[22];

        heroIdCount = heroIdCount + 1;
        character22.heroId = heroIdCount;
        character22.characterName = "Cassidy 'Red' Mercer";
        character22.age = 26;
        character22.era = "The Digital Renaissance";
        character22.cost = 2000;
        character22.characterClass = CharacterClass.Technomancer;
        character22.symbol = "A cybernetic phoenix rising from a circuit board";
        character22.health = 80;
        character22.strength = 10;
        character22.dexterity = 17;
        character22.intelligence = 19;
        character22.wisdom = 13;
        character22.charisma = 16;
        character22.defensePower = 9;
        character22.speed = 15;
        character22.magicPower = 12;
        character22.criticalHitChance = 14;
        character22.criticalHitDamage = 22;
        character22.accuracy = 18;
        character22.appearance = "Cassidy stands with a casual confidence, her jacket a vibrant declaration of her fiery spirit and tech expertise.";

        character22.backstory = "Born into a world where magic and technology coalesce, Cassidy Mercer became adept at weaving spells into circuits.";
        character22.personality = "Witty and daring, with a penchant for problem-solving that often leads her into uncharted territories.";
        character22.hobbiesAndInterests = "Augmenting her gear, urban exploration, and competitive hacking events.";
        character22.moralAlignment = "chaotic neutral";
        character22.flawsAndWeaknesses = "Her curiosity can land her in trouble, and her reliance on tech makes her vulnerable to anti-magic fields.";
        character22.strengthsAndPositiveTraits = "Tech wizardry, inventive mind, quick reflexes.";
        character22.personalGoals = "To craft the ultimate fusion of technology and arcane, transcending the limitations of both.";
        character22.location = "Wherever there's a signal, she's there, deck in hand, ready to dive into the digital fray.";
        character22.introductoryDialogue = "Cassidy Mercer in the flesh, or should I say code? Need a tech fix or a magic trick?";
        character22.attackLine = "Let's see how you handle a bit of techromancy!";
        character22.equipment = "Modded Hacker Interface (500 gold), Arcane Conductor Gauntlets (600 gold), Utility Belt with Various Gadgets (300 gold);";
        character22.specialPowers = "Code Weaver (manipulates digital environments), Spell Circuit (infuses gadgets with spells), Firewall (erects barriers of protective code);";
        character22.requests = "Components for her gadgets, ancient software, and lost spells for her digital grimoire.";
        character22.favoriteEnemy = "Corporate mages and black hat hackers.";
        character22.enemyName = "Kane 'Blackout' Vryce";
        character22.enemyDescription = "A rogue technomancer using his skills for control and chaos, opposing Cassidy's free-spirited ethos.";
        character22.killLine = "Reboot and try again.";
        character22.worldTitle = "The Neon Nexus";
        character22.worldActualName = "SciFiCity 3";
        character22.worldStory = "The Neon Nexus, a crossroads of innovation and tradition, where skyscrapers and spells stand side by side. It's here that Cassidy 'Red' Mercer made her name, diving deep into the underweb to expose the corrupt. Her latest escapade turned perilous when Kane 'Blackout' Vryce trapped her essence in a labyrinth of code. " +
        "To liberate Cassidy, one must collect the Five Cores of the Prime Network, guarded by Vryce's digital daemons. Navigate the data streams, dismantle the daemons, and decrypt Cassidy's code. Her mastery of tech and magic is crucial to the Nexus, where the next digital dawn is just beyond the horizon.";






        Character character23 = heroData.data[23];

        heroIdCount = heroIdCount + 1;
        character23.heroId = heroIdCount;
        character23.characterName = "Nathan 'Trailseeker' Drake";
        character23.age = 35;
        character23.era = "The New Age of Discovery";
        character23.cost = 2300;
        character23.characterClass = CharacterClass.Explorer;
        character23.symbol = "An ancient coin with a compass engraved on its face";
        character23.health = 88;
        character23.strength = 14;
        character23.dexterity = 16;
        character23.intelligence = 15;
        character23.wisdom = 12;
        character23.charisma = 17;
        character23.defensePower = 10;
        character23.speed = 14;
        character23.magicPower = 0;
        character23.criticalHitChance = 10;
        character23.criticalHitDamage = 24;
        character23.accuracy = 17;
        character23.appearance = "Nathan's rugged looks hint at the countless expeditions he's led through uncharted territories.";

        character23.backstory = "Heir to a legacy of explorers, Nathan has dedicated his life to uncovering the world's secrets, fueled by tales of hidden treasures and ancient civilizations.";
        character23.personality = "Charming and witty, Nathan can negotiate as deftly as he can navigate treacherous ruins.";
        character23.hobbiesAndInterests = "Historical research, collecting rare artifacts, and perfecting his parkour skills.";
        character23.moralAlignment = "neutral good";
        character23.flawsAndWeaknesses = "His drive for adventure sometimes puts him at odds with the law, and his sarcasm can rub people the wrong way.";
        character23.strengthsAndPositiveTraits = "Adaptable, highly intuitive, and resourceful, with a vast knowledge of historical lore.";
        character23.personalGoals = "To find the ultimate treasure that proves the legends of his ancestors were true.";
        character23.location = "Often off the grid but can be found at his favorite dive bar when in town.";
        character23.introductoryDialogue = "Nathan Drake, at your service. Looking for lost cities or sunken gold?";
        character23.attackLine = "Let's make history!";
        character23.equipment = "Reinforced Explorer's Gear (400 gold), Grappling Hook (300 gold), Waterproof Adventure Pack (500 gold);";
        character23.specialPowers = "Expert Climber (can scale almost any surface), Keen Intuition (uncovers hidden passages), Treasure Sense (locates valuable items);";
        character23.requests = "Maps to undiscovered places, old coins for his collection, and any leads on ancient myths.";
        character23.favoriteEnemy = "Tomb raiders and black market antiquity dealers.";
        character23.enemyName = "Victor 'The Viper' Vanloo";
        character23.enemyDescription = "A rival treasure hunter who will stop at nothing to beat Nathan to the prize.";
        character23.killLine = "End of the road, Vic.";
        character23.worldTitle = "The Lost Horizon";
        character23.worldActualName = "Adventure 2";
        character23.worldStory = "In the lush expanse of The Lost Horizon, where the earth hides secrets great and old, Nathan sought the Verdant Scepter, an artifact of untold power. Yet its discovery unleashed a trap, ensnaring him in a temporal loop within the jungle itself. " +
        "To break the cycle and recover Nathan, one must retrace his steps and locate the Five Keys of Ages, relics capable of controlling time, hidden within the Horizon's deepest reaches and guarded by its fiercest protectors. " +
        "Embark on this journey, unlock the temporal vault, and rescue Nathan 'Trailseeker' Drake, for his expertise is paramount to deciphering the past and securing the future.";






        Character character24 = heroData.data[24];

        heroIdCount = heroIdCount + 1;
        character24.heroId = heroIdCount;
        character24.characterName = "Brom Ironfist";
        character24.age = 132; // Dwarves are long-lived, and he's in his prime.
        character24.era = "Era of Deep Delving";
        character24.cost = 2700;
        character24.characterClass = CharacterClass.WarriorMage;
        character24.symbol = "An anvil surrounded by arcane runes";
        character24.health = 120;
        character24.strength = 20;
        character24.dexterity = 13;
        character24.intelligence = 14;
        character24.wisdom = 17;
        character24.charisma = 10;
        character24.defensePower = 22;
        character24.speed = 8;
        character24.magicPower = 15;
        character24.criticalHitChance = 12;
        character24.criticalHitDamage = 30;
        character24.accuracy = 15;
        character24.appearance = "His stern visage is framed by a thick golden beard, eyes sharp as the gems he covets.";

        character24.backstory = "Brom comes from a lineage of gemcutters, his life's work blending the forge's heat with the mystique of the arcane.";
        character24.personality = "Gruff and no-nonsense, yet with a heart as golden as his beard, he values honor above gold.";
        character24.hobbiesAndInterests = "Crafting magical artifacts, exploring ancient ruins, and indulging in a well-brewed ale.";
        character24.moralAlignment = "lawful good";
        character24.flawsAndWeaknesses = "His stubbornness is as solid as the mountains he calls home.";
        character24.strengthsAndPositiveTraits = "Resilient, fiercely loyal, and with a knack for combining magic with metallurgy.";
        character24.personalGoals = "To forge a masterpiece that blends every aspect of his heritage and skills.";
        character24.location = "Often found deep within the forges of the Iron Mountains or trading tales in the Ale Hall.";
        character24.introductoryDialogue = "I'm Brom Ironfist, master of the forge and arcane. What brings you to my hearth?";
        character24.attackLine = "Feel the might of the mountain!";
        character24.equipment = "Mithril-plated Dwarven Armor (1000 gold), Enchanted Battle Hammer (800 gold), Runed Cloak (400 gold);";
        character24.specialPowers = "Forgeheart's Flame (summons molten metal), Stonewarden's Shield (conjures a barrier of rock), Rune of Resilience (augments endurance);";
        character24.requests = "Rare ores, ancient dwarven tomes, and the perfect hops for his next brew.";
        character24.favoriteEnemy = "Goblins and those who desecrate the earth.";
        character24.enemyName = "Gorlim the Usurper";
        character24.enemyDescription = "A dark figure who seeks to control the mountains' riches by force and dark enchantments.";
        character24.killLine = "Back to the depths with ye!";
        character24.worldTitle = "The Forging Depths";
        character24.worldActualName = "Dungeon 4";
        character24.worldStory = "The Forging Depths, where fire and magic dance, and the heart of the mountain beats strong. Brom's greatest creation, the Heartstone Amulet, was tainted by Gorlim's curse, shattering and binding Brom's essence within the mountain he cherishes. " +
        "To reforge Brom Ironfist, five fragments of the Heartstone must be collected, each guarded by creatures twisted by dark magic and greed. " +
        "Venture into the depths, brave the darkness, reclaim the fragments, and revive Brom, for his mastery is crucial to repel the shadow that encroaches upon our world.";

        Character character25 = heroData.data[25];

        heroIdCount = heroIdCount + 1;
        character25.heroId = heroIdCount;
        character25.characterName = "Seraphina Emberfell";
        character25.age = 32;
        character25.era = "The Age of Ashes";
        character25.cost = 2600;
        character25.characterClass = CharacterClass.Warrior;
        character25.symbol = "A phoenix rising from flames";
        character25.health = 100;
        character25.strength = 17;
        character25.dexterity = 14;
        character25.intelligence = 12;
        character25.wisdom = 13;
        character25.charisma = 15;
        character25.defensePower = 18;
        character25.speed = 12;
        character25.magicPower = 11;
        character25.criticalHitChance = 14;
        character25.criticalHitDamage = 25;
        character25.accuracy = 16;
        character25.appearance = "Seraphina's gaze is fierce, her armor scorched yet gleaming—a testament to her fiery resolve.";

        character25.backstory = "Forged in the fires of the Molten Scar, Seraphina honed her will and blade alike, becoming a beacon of hope amidst chaos.";
        character25.personality = "A stoic presence, unyielding as the flames she wields, she inspires both fear and respect.";
        character25.hobbiesAndInterests = "Studying the art of flameforging, practicing combat tactics, and reciting warrior poetry.";
        character25.moralAlignment = "chaotic good";
        character25.flawsAndWeaknesses = "Her intensity can be daunting, her fiery temper as much a liability as a strength.";
        character25.strengthsAndPositiveTraits = "Dauntless courage, an unwavering sense of justice, and mastery over fire.";
        character25.personalGoals = "To quell the ancient Inferno Wyrms that threaten her homeland.";
        character25.location = "Amidst the embers of the battlefield or at the forge, where her blade was born.";
        character25.introductoryDialogue = "I am Seraphina Emberfell, the flame that cleaves the darkness. Why do you seek the fire's edge?";
        character25.attackLine = "By the blaze, be vanquished!";
        character25.equipment = "Flame-Kissed Plate Armor (1200 gold), Charred Greatsword (1000 gold), Fireward Circlet (400 gold);";
        character25.specialPowers = "Inferno's Embrace (engulfs her blade in fire), Ember Step (teleports short distances), Phoenix Cry (revitalizes allies);";
        character25.requests = "Obsidian shards, eternal embers, and tales of fire from distant lands.";
        character25.favoriteEnemy = "Ice mages and cold-hearted tyrants.";
        character25.enemyName = "Kaelen the Frostbringer";
        character25.enemyDescription = "An ice sorcerer whose chill aims to extinguish all warmth and light from Seraphina's world.";
        character25.killLine = "Ashes to ashes.";
        character25.worldTitle = "The Cinder Fields";
        character25.worldActualName = "Vikings 2";
        character25.worldStory = "The Cinder Fields, where flames meet flesh and spirits are tested. It was here Seraphina's fire burned brightest until Kaelen's frost quenched it, sealing her in a crystal of ice. " +
        "To free her, one must locate the Five Embers of Eternity, each hidden and guarded by Kaelen's frozen sentinels. " +
        "Thaw the ice, release the embers, and rekindle the flame that is Seraphina Emberfell, for only her fire can thaw the encroaching eternal winter.";


        Character character26 = heroData.data[26];

        heroIdCount = heroIdCount + 1;
        character26.heroId = heroIdCount;
        character26.characterName = "Grimar Frostbeard";
        character26.age = 147; // A testament to his resilience and experience.
        character26.era = "The Icy Epoch";
        character26.cost = 2800;
        character26.characterClass = CharacterClass.Berserker;
        character26.symbol = "Two crossed axes over a mountain";
        character26.health = 130;
        character26.strength = 19;
        character26.dexterity = 11;
        character26.intelligence = 12;
        character26.wisdom = 16;
        character26.charisma = 9;
        character26.defensePower = 23;
        character26.speed = 9;
        character26.magicPower = 8;
        character26.criticalHitChance = 13;
        character26.criticalHitDamage = 32;
        character26.accuracy = 14;
        character26.appearance = "Clad in frost-etched armor, Grimar's presence commands respect, his beard a chronicle of countless winters.";

        character26.backstory = "Descendant of kings, Grimar's saga is woven with battles fought against the encroaching ice of the north.";
        character26.personality = "Stern and unyielding as the blizzards of his homeland, yet his allies know the warmth of his loyalty.";
        character26.hobbiesAndInterests = "Forging weapons, recounting epic tales, and enduring the harshest of winter's challenges.";
        character26.moralAlignment = "lawful neutral";
        character26.flawsAndWeaknesses = "His fierce independence can isolate him, and his trust, once lost, is seldom regained.";
        character26.strengthsAndPositiveTraits = "Unmatched in battle, an inspiring leader, and deeply honorable.";
        character26.personalGoals = "To forge an alliance of all dwarven clans against the looming frost giant threat.";
        character26.location = "Patrolling the borders of the Icehammer Stronghold or bellowing orders in the heat of battle.";
        character26.introductoryDialogue = "Grimar Frostbeard stands before ye. Speak your purpose or stand aside!";
        character26.attackLine = "For the glory of the Icehammer!";
        character26.equipment = "Frostforged Plate Mail (1300 gold), Twin Battleaxes of the Tundra (1100 gold), Snowbear Fur Cloak (400 gold);";
        character26.specialPowers = "Winter's Endurance (resists cold damage), Avalanche Charge (a devastating rush attack), Ancestor's Fury (increases attack power);";
        character26.requests = "Volcanic glass, tales of heroism, and exotic ales for the Stronghold's vaults.";
        character26.favoriteEnemy = "Frost giants and arctic dragons.";
        character26.enemyName = "Jokul the Iceheart";
        character26.enemyDescription = "A frost giant chieftain who seeks to bury the dwarven realms in eternal ice.";
        character26.killLine = "May the thaw claim you, beast!";
        character26.worldTitle = "The Frozen Wastes";
        character26.worldActualName = "Vikings 3";
        character26.worldStory = "The Frozen Wastes—a realm where the winds bite sharper than steel. Grimar, son of the Icehammer lineage, held the line against a horde of frost giants. In his last stand at Jokul's Pass, he was outmaneuvered and encased in a prison of glacial ice. " +
        "To liberate Grimar, the five Flames of the Hearth must be reignited, each extinguished and hidden by Jokul's kin throughout the Wastes. " +
        "Undertake this quest, face the biting cold, and restore the fire to Grimar Frostbeard, for without him, the dwarven clans might never see the spring.";


        Character character27 = heroData.data[27];

        heroIdCount = heroIdCount + 1;
        character27.heroId = heroIdCount;
        character27.characterName = "Liam Sunward";
        character27.age = 29;
        character27.era = "The Epoch of Enlightenment";
        character27.cost = 2200;
        character27.characterClass = CharacterClass.Warrior;
        character27.symbol = "A golden sunburst over an open book";
        character27.health = 92;
        character27.strength = 14;
        character27.dexterity = 15;
        character27.intelligence = 18;
        character27.wisdom = 12;
        character27.charisma = 17;
        character27.defensePower = 11;
        character27.speed = 14;
        character27.magicPower = 10;
        character27.criticalHitChance = 10;
        character27.criticalHitDamage = 20;
        character27.accuracy = 17;
        character27.appearance = "Liam's confident smile and sharp eyes suggest a life of adventure and discovery.";

        character27.backstory = "Hailing from a lineage of scholars, Liam Sunward turned his thirst for knowledge into a quest for ancient truths hidden in forgotten corners of the world.";
        character27.personality = "Liam's charm is disarming, his wit quick, and his thirst for adventure unquenchable.";
        character27.hobbiesAndInterests = "Deciphering old texts, charting unexplored lands, and collecting rare artifacts.";
        character27.moralAlignment = "neutral good";
        character27.flawsAndWeaknesses = "His curiosity knows few bounds, often leading him into peril.";
        character27.strengthsAndPositiveTraits = "Liam is resourceful, articulate, and knowledgeable in lost histories and arcane lore.";
        character27.personalGoals = "To uncover a lost civilization and its secrets, proving the legends of old to be more than mere myth.";
        character27.location = "In the hallowed halls of the Grand Library or navigating the ruins of an ancient temple.";
        character27.introductoryDialogue = "Greetings, I'm Liam Sunward. Need guidance through ancient ruins or perhaps a translator for that cryptic scroll?";
        character27.attackLine = "For discovery and enlightenment!";
        character27.equipment = "Explorer’s Attire (500 gold), Sturdy Boots (300 gold), Leather Satchel Filled with Maps and Tools (400 gold);";
        character27.specialPowers = "Linguist's Insight (understands any language), Lightfoot (moves silently), Arcane Disarmament (neutralizes traps magically);";
        character27.requests = "Manuscripts of forgotten lore, celestial charts, and rare gemstones for study.";
        character27.favoriteEnemy = "Tomb robbers and knowledge-hoarding sorcerers.";
        character27.enemyName = "Varick the Silencer";
        character27.enemyDescription = "A cunning mage who seals away knowledge, believing some truths should remain hidden forever.";
        character27.killLine = "The truth will be heard!";
        character27.worldTitle = "The Shrouded Isles";
        character27.worldActualName = "Pirates 3";
        character27.worldStory = "The Shrouded Isles, veiled by mists and secrets. It was here Liam sought the Whispering Compass, a relic said to point toward truths unseen. In his moment of discovery, a curse struck, shrouding him in silence and shadow. " +
        "To restore Liam's voice and bring his discoveries to light, the five Echoing Conches of the isles must be found and sounded. " +
        "Brave the mists, confront the isle's spectral guardians, and reunite Liam with his voice, for his knowledge will illuminate paths yet unseen and stories untold.";


        Character character28 = heroData.data[28];

        heroIdCount = heroIdCount + 1;
        character28.heroId = heroIdCount;
        character28.characterName = "Evelyn Greycastle";
        character28.age = 24;
        character28.era = "Era of Sanctity";
        character28.cost = 2400;
        character28.characterClass = CharacterClass.Paladin;
        character28.symbol = "A lion's head over a shield";
        character28.health = 110;
        character28.strength = 16;
        character28.dexterity = 13;
        character28.intelligence = 14;
        character28.wisdom = 15;
        character28.charisma = 16;
        character28.defensePower = 20;
        character28.speed = 10;
        character28.magicPower = 13;
        character28.criticalHitChance = 12;
        character28.criticalHitDamage = 26;
        character28.accuracy = 15;
        character28.appearance = "Evelyn's demeanor is calm yet vigilant, her armor adorned with the symbols of her sacred oath.";

        character28.backstory = "Orphaned at a young age, Evelyn was raised within the walls of the Sanctified Order, taught that her life's purpose is to protect those who cannot protect themselves.";
        character28.personality = "Compassionate and determined, Evelyn carries the weight of her responsibilities with grace and strength.";
        character28.hobbiesAndInterests = "Meditation, practicing combat maneuvers, and studying the lore of her Order.";
        character28.moralAlignment = "lawful good";
        character28.flawsAndWeaknesses = "Her devotion to her duty sometimes blinds her to the complexities of the world outside her Order.";
        character28.strengthsAndPositiveTraits = "Unwavering faith, skilled in combat, and a beacon of hope to her allies.";
        character28.personalGoals = "To retrieve the lost artifacts of her Order and restore their sanctuaries to their former glory.";
        character28.location = "Patrolling the ancient ruins under her care or in the Order's temple.";
        character28.introductoryDialogue = "Evelyn Greycastle, keeper of the sacred. By what right do you enter these hallowed grounds?";
        character28.attackLine = "In the name of the sanctified, you shall be judged!";
        character28.equipment = "Sacred Plate Armor (1100 gold), Blessed Longsword (900 gold), Sanctum's Aegis Shield (500 gold);";
        character28.specialPowers = "Divine Smite (empowers her blade with holy light), Aegis Aura (protects nearby allies), Sacred Veil (cloaks her presence);";
        character28.requests = "Sacred texts, holy symbols, and rare incense for ritual purposes.";
        character28.favoriteEnemy = "Desecrators and profaners of sacred sites.";
        character28.enemyName = "Mordred the Blasphemer";
        character28.enemyDescription = "A fallen knight who now seeks to usurp the power of sacred places for his dark ambitions.";
        character28.killLine = "May you find redemption in the next life.";
        character28.worldTitle = "The Eternal Bastion";
        character28.worldActualName = "Knights 2";
        character28.worldStory = "Within the Eternal Bastion, the spirits of noble warriors echo, guarding ancient wisdom. It was here Evelyn faced Mordred, a battle of light against dark. Struck down but not destroyed, her essence was bound to the Bastion's walls by Mordred's curse. " +
        "To free her, the Five Sigils of Virtue, each a testament to the knightly virtues, must be reclaimed from the corruption that Mordred has spread. " +
        "Venture into the sanctuaries, confront the fallen guardians, and restore purity to the Bastion, for Evelyn Greycastle's valor and leadership are vital in the looming battle for the soul of the realm.";


        Character character29 = heroData.data[29];

        heroIdCount = heroIdCount + 1;
        character29.heroId = heroIdCount;
        character29.characterName = "Finnian ‘Seabreaker’ Thorne";
        character29.age = 34;
        character29.era = "The Maritime Age";
        character29.cost = 2500;
        character29.characterClass = CharacterClass.Warrior;
        character29.symbol = "A ship's wheel and the cresting wave";
        character29.health = 105;
        character29.strength = 15;
        character29.dexterity = 18;
        character29.intelligence = 14;
        character29.wisdom = 13;
        character29.charisma = 16;
        character29.defensePower = 12;
        character29.speed = 16;
        character29.magicPower = 0;
        character29.criticalHitChance = 15;
        character29.criticalHitDamage = 28;
        character29.accuracy = 17;
        character29.appearance = "Finnian's rugged demeanor is matched by a gaze as deep as the ocean he calls home.";

        character29.backstory = "Son of a shipwright, Finnian Thorne was born with saltwater in his veins and a horizon that beckons beyond the ordinary.";
        character29.personality = "A natural leader, his voice carries the calm of still waters and the fury of a storm.";
        character29.hobbiesAndInterests = "Navigating by the stars, collecting sea charts, and singing shanties.";
        character29.moralAlignment = "chaotic good";
        character29.flawsAndWeaknesses = "His love for freedom and the sea can clash with the confines of society and duty.";
        character29.strengthsAndPositiveTraits = "Expert navigator, fearless in the face of adversity, and a charismatic leader.";
        character29.personalGoals = "To discover a passage to a mythical island said to hold treasures beyond imagining.";
        character29.location = "Either at the helm of his ship, The Mariner's Return, or at port, sharing tales of the sea.";
        character29.introductoryDialogue = "Finnian Thorne's the name, charting the uncharted's my game. What's your venture?";
        character29.attackLine = "By the power of the tides!";
        character29.equipment = "Ocean's Edge Cutlass (900 gold), Navigator's Leather Armor (800 gold), Trusty Compass (200 gold);";
        character29.specialPowers = "Stormcaller (conjures sea storms), Swift Current (increases agility), Kraken's Grasp (entangles enemies);";
        character29.requests = "Rare spices, forgotten sea lore, and a token from distant shores.";
        character29.favoriteEnemy = "Pirates and leviathans of the deep.";
        character29.enemyName = "Barnacle-Beard the Cruel";
        character29.enemyDescription = "A notorious pirate who leaves nothing but sunken ships and broken lives in his wake.";
        character29.killLine = "To the depths with you!";
        character29.worldTitle = "The Endless Blue";
        character29.worldActualName = "Pirates 4";
        character29.worldStory = "In the vast expanse of The Endless Blue, where the sky kisses the sea, Finnian Thorne, known as ‘Seabreaker’, sought the Whispering Cove. But an ensnaring mist by Barnacle-Beard’s magic bound him to the very waters he loves. " +
        "To release him, one must seek the Five Shells of the Ocean's Song, hidden in the depths and guarded by sea beasts. " +
        "Embark on this journey, brave the unforgiving sea, retrieve the shells, and free Finnian, for his knowledge of the waves is key to navigating the perilous waters that await.";

        Character character30 = heroData.data[30];

        heroIdCount = heroIdCount + 1;
        character30.heroId = heroIdCount;
        character30.characterName = "Akari Windblade";
        character30.age = 27;
        character30.era = "The Shogunate Epoch";
        character30.cost = 3000;
        character30.characterClass = CharacterClass.Warrior;
        character30.symbol = "A cherry blossom against a crescent moon";
        character30.health = 98;
        character30.strength = 15;
        character30.dexterity = 17;
        character30.intelligence = 16;
        character30.wisdom = 14;
        character30.charisma = 18;
        character30.defensePower = 16;
        character30.speed = 15;
        character30.magicPower = 0;
        character30.criticalHitChance = 10;
        character30.criticalHitDamage = 24;
        character30.accuracy = 18;
        character30.appearance = "Akari's poise is as unyielding as her finely honed blade, her gaze as piercing as the steel she wields.";

        character30.backstory = "Born to a line of esteemed warriors, Akari blends the art of the sword with the subtlety of the wind.";
        character30.personality = "With a presence both serene and commanding, she embodies the dual nature of a peaceful warrior.";
        character30.hobbiesAndInterests = "Practicing the art of iaido, composing haiku, and engaging in the tea ceremony.";
        character30.moralAlignment = "lawful neutral";
        character30.flawsAndWeaknesses = "Her adherence to honor can clash with the chaotic nature of the world.";
        character30.strengthsAndPositiveTraits = "Disciplined, quick-witted, and a master of blade and strategy.";
        character30.personalGoals = "To perfect her mastery of the sword and uphold her family's legacy.";
        character30.location = "Within the dojo of her ancestors or walking contemplatively among the cherry blossoms.";
        character30.introductoryDialogue = "I am Akari Windblade, of the Windblade lineage. To whom do I have the honor of speaking?";
        character30.attackLine = "May the wind guide my blade!";
        character30.equipment = "Ancestral Katana (1200 gold), Silk-Woven Armor (1100 gold), Windwalker's Sash (700 gold);";
        character30.specialPowers = "Whispering Cut (strikes with the silence of a breeze), Spirit Step (dashes with unmatched speed), Ancestor's Guard (summons a protective spirit);";
        character30.requests = "Ancient scrolls, rare kimonos, and the finest ink for her calligraphy.";
        character30.favoriteEnemy = "Dishonorable warriors and agents of chaos.";
        character30.enemyName = "Rin the Shadowblade";
        character30.enemyDescription = "A rogue ninja who forsook the path of honor, using her skills for deception and subterfuge.";
        character30.killLine = "Honor be your guide to the afterlife.";
        character30.worldTitle = "The Blossom Sanctum";
        character30.worldActualName = "Samurai 3";
        character30.worldStory = "The Blossom Sanctum, where tranquility reigns and the warrior's spirit is as alive as the blooming sakura. It was in the sanctum's heart that Akari dueled Rin the Shadowblade, a contest of honor versus treachery. Defeated but not dishonored, Akari was bound in shadow, her spirit yearning for the light of day. " +
        "To break her bonds, one must seek the Five Seals of Virtue, each a testament to the samurai's code, scattered and hidden by deceit. " +
        "Embark on the path of the warrior, outsmart the traps laid by shadows, retrieve the Seals, and restore Akari Windblade to her rightful place, for her blade is needed to cut through the darkness that looms on the horizon.";


        Character character31 = heroData.data[31];

        heroIdCount = heroIdCount + 1;
        character31.heroId = heroIdCount;
        character31.characterName = "Sir Tristan Veil";
        character31.age = 35; // His true age is obscured by his enigmatic presence.
        character31.era = "The Age of Chivalry";
        character31.cost = 3200;
        character31.characterClass = CharacterClass.Warrior;
        character31.symbol = "A closed helm above a shrouded crest";
        character31.health = 115;
        character31.strength = 18;
        character31.dexterity = 12;
        character31.intelligence = 13;
        character31.wisdom = 15;
        character31.charisma = 10;
        character31.defensePower = 22;
        character31.speed = 10;
        character31.magicPower = 5;
        character31.criticalHitChance = 10;
        character31.criticalHitDamage = 30;
        character31.accuracy = 16;
        character31.appearance = "Tristan's armor is as much a riddle as his past, with neither giving away any secrets.";

        character31.backstory = "A silent guardian whose past deeds echo in the halls of legend, but whose story remains untold.";
        character31.personality = "His silence speaks volumes, and his actions on the battlefield shout more than words ever could.";
        character31.hobbiesAndInterests = "Studying the art of war, maintaining his arms and armor, and contemplating the virtues of knighthood.";
        character31.moralAlignment = "lawful neutral";
        character31.flawsAndWeaknesses = "His secretive nature sometimes alienates allies, and his identity can be a solitary burden.";
        character31.strengthsAndPositiveTraits = "Indomitable will, masterful skill-at-arms, and unbreakable loyalty.";
        character31.personalGoals = "To uphold the codes of knighthood and protect the realm from threats both within and without.";
        character31.location = "Patrolling the ramparts of the kingdom's greatest fortress or within the confines of the mysterious Order of the Veil.";
        character31.introductoryDialogue = "You stand in the presence of Tristan Veil. State your purpose, for my patience is as limited as my vow of silence.";
        character31.attackLine = "In silence, truth!";
        character31.equipment = "Veiled Plate Armor (1300 gold), Greatsword of Whispers (1200 gold), Helm of the Hidden Face (700 gold);";
        character31.specialPowers = "Silent Strike (attacks that make no sound), Guardian's Shroud (can become nearly invisible), Echoing Parry (deflects attacks with a chance to disarm);";
        character31.requests = "Rare tomes on the history of knights, silent weapons, and anything that can help solve the riddle of his past.";
        character31.favoriteEnemy = "Unjust rulers and brigands who prey upon the weak.";
        character31.enemyName = "Malikar the Usurper";
        character31.enemyDescription = "A tyrant who whispers lies and discord, seeking to unravel the fabric of the kingdom from within.";
        character31.killLine = "Be silenced, deceiver.";
        character31.worldTitle = "The Citadel of Whispers";
        character31.worldActualName = "Knights 3";
        character31.worldStory = "The Citadel of Whispers, where shadows murmur and the silent speak. Sir Tristan's last stand against Malikar left him not dead, but imprisoned within his own armor, a living specter bound to the citadel. " +
        "To release him, the Five Sigils of Silence must be gathered, each one a silent testament to an act of valor, each ensnared by Malikar's web of deceit. " +
        "Challenge the quietude, unveil the secrets, and release Tristan from his silent vigil, for his blade and his unwavering courage are paramount to thwarting the darkness that Malikar has sown.";


        Character character32 = heroData.data[32];

        heroIdCount = heroIdCount + 1;
        character32.heroId = heroIdCount;
        character32.characterName = "Gareth Ironclad";
        character32.age = 32;
        character32.era = "The Underworld Epoch";
        character32.cost = 2800;
        character32.characterClass = CharacterClass.Warrior;
        character32.symbol = "A shield bearing the mark of an ancient labyrinth";
        character32.health = 120;
        character32.strength = 19;
        character32.dexterity = 12;
        character32.intelligence = 14;
        character32.wisdom = 16;
        character32.charisma = 13;
        character32.defensePower = 25;
        character32.speed = 8;
        character32.magicPower = 6;
        character32.criticalHitChance = 8;
        character32.criticalHitDamage = 32;
        character32.accuracy = 15;
        character32.appearance = "Gareth's battle-scarred armor and determined eyes tell a tale of unyielding courage.";

        character32.backstory = "Forged in the fires of war and quenched in the shadows of treachery, Gareth has faced the abyss and emerged the harder for it.";
        character32.personality = "Stoic and resolute, Gareth's resolve is as unbreakable as the steel he dons.";
        character32.hobbiesAndInterests = "Maintaining his equipment, studying ancient warfare, and testing his mettle against the dangers of the deep.";
        character32.moralAlignment = "neutral good";
        character32.flawsAndWeaknesses = "His determination can sometimes border on recklessness, leading him into perils untold.";
        character32.strengthsAndPositiveTraits = "Fearless in the face of danger, an inspiring leader, and unmatched in physical combat.";
        character32.personalGoals = "To unearth the secrets of the ancient dungeons and to claim a legendary weapon lost to time.";
        character32.location = "Exploring the darkest depths of the world's most dangerous dungeons or planning his next expedition in a dimly lit war room.";
        character32.introductoryDialogue = "I am Gareth Ironclad, the darkness holds no fear for me. Will you join me in the plunge into the abyss?";
        character32.attackLine = "For glory, for honor!";
        character32.equipment = "Fortified Mail (1400 gold), Crested Warhammer (1000 gold), Torch of Depths (400 gold);";
        character32.specialPowers = "Iron Will (immune to fear and mind control), Earthshaker (can cause tremors), Monster's Bane (increased damage to creatures of the dark);";
        character32.requests = "Relics from the deep, maps of forgotten tunnels, and tales of lost cities.";
        character32.favoriteEnemy = "Monstrous denizens that lurk below and the treacherous terrain itself.";
        character32.enemyName = "Drogan the Shadow Lurker";
        character32.enemyDescription = "A creature that thrives in darkness, its very presence a blight upon the living.";
        character32.killLine = "Back to the shadows from whence you came!";
        character32.worldTitle = "The Forlorn Caverns";
        character32.worldActualName = "Dungeon 4";
        character32.worldStory = "The Forlorn Caverns, a labyrinth of despair where many a hero has met their doom. Here, Gareth challenged Drogan, only to be outmatched by treachery. Bound in chains of shadow, he awaits a champion to shatter his bonds. " +
        "To liberate Gareth, the Five Runestones of Light must be reclaimed from the darkness that consumes the caverns. " +
        "Take up the mantle, navigate the treacherous paths, vanquish the evil within, and free Gareth Ironclad, for his might and leadership are indispensable in the looming battle against the darkness that encroaches upon the land above.";


        Character character33 = heroData.data[33];

        heroIdCount = heroIdCount + 1;
        character33.heroId = heroIdCount;
        character33.characterName = "Bjorn Stormheart";
        character33.age = 36;
        character33.era = "The Viking Ascendancy";
        character33.cost = 2900;
        character33.characterClass = CharacterClass.Berserker;
        character33.symbol = "Two axes crossed over a thundercloud";
        character33.health = 130;
        character33.strength = 22;
        character33.dexterity = 13;
        character33.intelligence = 11;
        character33.wisdom = 10;
        character33.charisma = 17;
        character33.defensePower = 18;
        character33.speed = 14;
        character33.magicPower = 4;
        character33.criticalHitChance = 12;
        character33.criticalHitDamage = 26;
        character33.accuracy = 14;
        character33.appearance = "Bjorn’s presence is as formidable as a storm-tossed sea, his fiery beard a banner of his fervor.";

        character33.backstory = "Raised in the harsh northern fjords, Bjorn is as untamed as the winds that lash his homeland.";
        character33.personality = "As boisterous as he is brave, Bjorn’s laughter is as loud as his battle cries.";
        character33.hobbiesAndInterests = "Feasting, boasting of past exploits, and forging weapons worthy of the gods.";
        character33.moralAlignment = "chaotic neutral";
        character33.flawsAndWeaknesses = "His thirst for battle can sometimes lead to recklessness, his pride as sturdy and dangerous as his axe.";
        character33.strengthsAndPositiveTraits = "Unmatched in raw power, unwavering loyalty, and a fearsome reputation in combat.";
        character33.personalGoals = "To die a glorious death in battle and to have his name echo through the halls of Valhalla.";
        character33.location = "Wherever the fight is fiercest or in the mead hall, raising a horn to his brethren.";
        character33.introductoryDialogue = "I am Bjorn Stormheart! Will you drink and fight with me, or cower in the shadows?";
        character33.attackLine = "For glory and Valhalla!";
        character33.equipment = "Runed War Axes (1500 gold), Chainmail of the Northern Gale (900 gold), Viking War Horn (500 gold);";
        character33.specialPowers = "Fury of the Gale (whirlwind attack), Heart of Frost (resistance to cold and fear), Echoes of Valhalla (rallying call to allies);";
        character33.requests = "Treasures worthy of a warrior’s legend, tales of new lands, and challenges to his strength.";
        character33.favoriteEnemy = "Sea serpents and rival Viking lords.";
        character33.enemyName = "Svart the Betrayer";
        character33.enemyDescription = "A former shield-brother turned foe, whose deceit is as sharp as his blade.";
        character33.killLine = "To the depths with your treachery!";
        character33.worldTitle = "The Frostbound Peaks";
        character33.worldActualName = "Vikings 2";
        character33.worldStory = "The Frostbound Peaks, where the cold bites as fiercely as the warriors who call it home. It was here Bjorn faced Svart, only to be ensnared by his treachery and left in icy stasis. " +
        "To free him, the Five Horns of Valhalla, instruments of his ancestors’ might, must be sounded once more, each guarded by beasts as fierce as the winter. " +
        "Take up your axe, brave the relentless cold, best the guardians, and shatter the ice that binds Bjorn Stormheart, for his might is needed to quell the tempest that threatens the lands beyond the peaks.";


        Character character34 = heroData.data[34];

        heroIdCount = heroIdCount + 1;
        character34.heroId = heroIdCount;
        character34.characterName = "Katsuro, the Jade Sentinel";
        character34.age = 40;
        character34.era = "The Edo Enlightenment";
        character34.cost = 3100;
        character34.characterClass = CharacterClass.Warrior;
        character34.symbol = "A crane in flight against a full moon";
        character34.health = 110;
        character34.strength = 17;
        character34.dexterity = 18;
        character34.intelligence = 15;
        character34.wisdom = 16;
        character34.charisma = 14;
        character34.defensePower = 20;
        character34.speed = 12;
        character34.magicPower = 10;
        character34.criticalHitChance = 15;
        character34.criticalHitDamage = 28;
        character34.accuracy = 19;
        character34.appearance = "Katsuro’s armor is adorned with jade and carries the weight of his solemn vows.";

        character34.backstory = "Born to a proud lineage of warriors, Katsuro wields his blade not only in battle but as a brush with which to paint his legacy.";
        character34.personality = "Measured and precise, Katsuro speaks with the wisdom of the ancients and the sharpness of a katana’s edge.";
        character34.hobbiesAndInterests = "Meditation, calligraphy, and the meticulous care of his ancestral armor and weapons.";
        character34.moralAlignment = "lawful good";
        character34.flawsAndWeaknesses = "Bound by honor, his code sometimes blinds him to the nuances of the shadowy world.";
        character34.strengthsAndPositiveTraits = "Unrivaled discipline, strategic genius, and a master of martial arts.";
        character34.personalGoals = "To live a life worthy of his ancestors and to die with honor, his name a worthy addition to his family’s history.";
        character34.location = "In the quiet of his dojo, perfecting his art, or advising lords on matters of war and peace.";
        character34.introductoryDialogue = "I am Katsuro. Let us walk the path of honor together, with hearts unclouded and blades unsheathed.";
        character34.attackLine = "For honor and the way of the warrior!";
        character34.equipment = "Jade-infused Katana (1800 gold), Artisan's crafted Do (armor) (1000 gold), Bamboo Flute (300 gold);";
        character34.specialPowers = "Way of the Crane (elegance in attack, defense), Spirit of the Ancestors (summon ancestral wisdom in battle), Jade Strike (empowered attacks with jade energy);";
        character34.requests = "Ancient scrolls, rare jades, and challenges worthy of his blade.";
        character34.favoriteEnemy = "Dishonorable warriors and shadowy assassins.";
        character34.enemyName = "Oni no Ken, the Demon Blade";
        character34.enemyDescription = "A samurai fallen from grace, now a mercenary whose blade is as cursed as his fate.";
        character34.killLine = "May you find honor in the next life.";
        character34.worldTitle = "The Shrouded Gardens";
        character34.worldActualName = "Samurai 3";
        character34.worldStory = "The Shrouded Gardens, where silence speaks of hidden dishonor. Here, Katsuro faced Oni no Ken, his blade poisoned not by venom, but by betrayal. " +
        "Trapped in a duel eternal, frozen by Oni no Ken's dark sorcery, Katsuro waits for redemption. " +
        "To free him, the Five Jade Pendants of Virtue must be collected, each a symbol of the samurai’s path, corrupted by Oni no Ken's touch. " +
        "Seek out the gardens, reclaim the virtues, confront the shadows, and release Katsuro, the Jade Sentinel. His blade, his wisdom, and his honor are needed to restore balance and fend off the darkness that threatens the realm.";


        Character character35 = heroData.data[35];

        heroIdCount = heroIdCount + 1;
        character35.heroId = heroIdCount;
        character35.characterName = "Tiberius, the Iron General";
        character35.age = 48;
        character35.era = "The Era of Conquest";
        character35.cost = 3500;
        character35.characterClass = CharacterClass.Warrior;
        character35.symbol = "A golden eagle clutching a set of arrows";
        character35.health = 115;
        character35.strength = 18;
        character35.dexterity = 12;
        character35.intelligence = 17;
        character35.wisdom = 16;
        character35.charisma = 19;
        character35.defensePower = 21;
        character35.speed = 10;
        character35.magicPower = 5;
        character35.criticalHitChance = 10;
        character35.criticalHitDamage = 30;
        character35.accuracy = 18;
        character35.appearance = "Tiberius’s steel gaze is as sharp as the blade he wields, his armor a tapestry of his storied past";

        character35.backstory = "From a young legionnaire to the esteemed Iron General, Tiberius shaped his life with the rigor of military discipline and the art of war";
        character35.personality = "As strategic in council as he is in combat, Tiberius commands respect with a voice that echoes the might of the legions";
        character35.hobbiesAndInterests = "Studying ancient war tactics, overseeing training of elite soldiers, and perfecting his combat techniques";
        character35.moralAlignment = "lawful neutral";
        character35.flawsAndWeaknesses = "His unwavering commitment to duty often blinds him to the simpler pleasures of life";
        character35.strengthsAndPositiveTraits = "A strategic mastermind, formidable combatant, and a beacon of leadership";
        character35.personalGoals = "To ensure the legacy of his empire endures through the ages and to be remembered as the greatest general of his time";
        character35.location = "In the war room plotting the next campaign, or on the front lines leading his soldiers to victory";
        character35.introductoryDialogue = "I am General Tiberius. Under my command, we shall carve out our destiny";
        character35.attackLine = "For the Empire and its glory!";
        character35.equipment = "Centurion’s Gladius (1800 gold), Embossed Lorica Segmentata (armor) (1200 gold), Legionnaire’s Scutum (shield) (500 gold)";
        character35.specialPowers = "Tactician’s Insight (battlefield control), Iron Will (unyielding fortitude), Legion’s Call (summoning of phantom legionnaires)";
        character35.requests = "Relics that speak of the empire’s greatness, rare strategies, and challenges fit for a general";
        character35.favoriteEnemy = "Rebellious usurpers and foreign invaders";
        character35.enemyName = "Maximus the Usurper";
        character35.enemyDescription = "A once-trusted centurion who now wields his ambition like a dagger in the dark";
        character35.killLine = "In defeat, may you learn the price of betrayal";
        character35.worldTitle = "The Ageless Dojo";
        character35.worldActualName = "Samurai 1";
        character35.worldStory = "Within the Ageless Dojo, ancient traditions clash with the art of war. It was here Tiberius trained, away from his homeland, learning the samurai's ways of honor and swordsmanship. " +
        "Betrayed during a sacred duel and bound by dark enchantments into an armor of unbreakable steel, he now stands as a silent sentinel. " +
        "To free him, one must gather the Five Sigils of Command, scattered throughout the lands and guarded by samurai spirits turned bitter with age. " +
        "Challenge the past, command the present, and forge a future where the Iron General might lead once more in the battle against darkness";



        Character character36 = heroData.data[36];

        heroIdCount = heroIdCount + 1;
        character36.heroId = heroIdCount;
        character36.characterName = "Eirik the Frostborn";
        character36.age = 34;
        character36.era = "The Frozen Epoch";
        character36.cost = 2500;
        character36.characterClass = CharacterClass.Berserker;
        character36.symbol = "A silver bear paw overlaid on a field of ice";
        character36.health = 120;
        character36.strength = 20;
        character36.dexterity = 14;
        character36.intelligence = 10;
        character36.wisdom = 8;
        character36.charisma = 15;
        character36.defensePower = 18;
        character36.speed = 12;
        character36.magicPower = 0;
        character36.criticalHitChance = 15;
        character36.criticalHitDamage = 40;
        character36.accuracy = 12;
        character36.appearance = "Eirik's gaze is as piercing as the winter winds, and his presence as commanding as the towering fjords";

        character36.backstory = "Son of the chieftain, Eirik was born during the harshest winter, foretold to wield the might of the blizzard";
        character36.personality = "Though his voice booms like thunderous avalanches, Eirik possesses the calmness of the glacial plains";
        character36.hobbiesAndInterests = "Carving runes into ancient stones, hunting the mighty ice bears, and recounting sagas by the fire";
        character36.moralAlignment = "neutral good";
        character36.flawsAndWeaknesses = "His fury, once awakened, knows no friend from foe, a whirlwind of destruction";
        character36.strengthsAndPositiveTraits = "Unmatched endurance, fierce loyalty, and a heart that burns hotter than any forge";
        character36.personalGoals = "To unite the scattered clans and lead his people to a new age of prosperity";
        character36.location = "Within the halls of his ancestors or on the frostbitten battlegrounds";
        character36.introductoryDialogue = "I am Eirik, son of the mountain, heart of the storm";
        character36.attackLine = "Feel the bite of the north!";
        character36.equipment = "Runic War Axe (2000 gold), Frostwoven Raiment (750 gold), Shield of the Tundra (500 gold)";
        character36.specialPowers = "Frost Fury (unleashes a chilling battle rage), Winter's Resilience (immune to cold), Ancestral Echoes (summons the spirits of past warriors)";
        character36.requests = "Ancient relics of the old gods, tales of lands beyond the sea, and challenges to test his might";
        character36.favoriteEnemy = "The fire giants from beyond the World's Edge Mountains";
        character36.enemyName = "Surt the Flamebearer";
        character36.enemyDescription = "A giant from a realm of fire, seeking to melt the icy heart of Eirik's homeland";
        character36.killLine = "May the ice claim you, fire spawn";
        character36.worldTitle = "The Shard Valleys";
        character36.worldActualName = "Vikings 1";
        character36.worldStory = "Listen well, apprentice, for in the Shard Valleys lies a saga most chilling. Eirik, the Frostborn, once rallied the clans against invaders but was ensnared by a witch's curse during the great aurora. " +
        "Imprisoned in ice yet conscious, his soul calls out across the realms. To free him, you must gather the Five Relics of the Frost, each ensconced in the heart of a glacial labyrinth. " +
        "Brave the frozen guardians, outwit the cunning ice wraiths, and awaken the Frostborn. His might and wisdom shall be invaluable in our quest, for only together can we thaw the encroaching doom that seeks to engulf our world";


        Character character37 = heroData.data[37];

        heroIdCount = heroIdCount + 1;
        character37.heroId = heroIdCount;
        character37.characterName = "Isabela the Seafarer";
        character37.age = 28;
        character37.era = "The Golden Age of Sail";
        character37.cost = 3000;
        character37.characterClass = CharacterClass.Corsair;
        character37.symbol = "A golden compass rose with a sapphire at its heart";
        character37.health = 100;
        character37.strength = 15;
        character37.dexterity = 18;
        character37.intelligence = 17;
        character37.wisdom = 14;
        character37.charisma = 20;
        character37.defensePower = 12;
        character37.speed = 17;
        character37.magicPower = 5;
        character37.criticalHitChance = 20;
        character37.criticalHitDamage = 25;
        character37.accuracy = 19;
        character37.appearance = "Isabela stands defiantly, a rapier at her hip, her gaze as sharp as the blade she wields";

        character37.backstory = "Once a noble's daughter, Isabela turned to piracy to escape a life of dull propriety and seek freedom";
        character37.personality = "Charming and cunning, Isabela is a master of wit, able to navigate treachery and diplomacy with ease";
        character37.hobbiesAndInterests = "Studying ancient maps, collecting rare artifacts, and practicing swordplay";
        character37.moralAlignment = "chaotic neutral";
        character37.flawsAndWeaknesses = "Her reckless pursuit of treasure can lead her into dangerous waters";
        character37.strengthsAndPositiveTraits = "Quick reflexes, an unmatched navigator, and a loyalty to her crew that rivals the fiercest of captains";
        character37.personalGoals = "To discover the lost treasures of the legendary Sea Kings";
        character37.location = "Aboard her ship, The Siren's Call, or negotiating in the shadowy taverns of Port Marrow";
        character37.introductoryDialogue = "Ahoy there! Name's Isabela. Looking to chart a course to fortune and glory?";
        character37.attackLine = "Let's show these scallywags a proper sea welcome!";
        character37.equipment = "Captain's cutlass (1500 gold), embossed leather vest (500 gold), sea-charmed amulet (1000 gold)";
        character37.specialPowers = "Gale's Whisper (summons winds to propel her ship), Kraken's Grasp (entangles enemies with spectral tentacles), Siren's Guile (disorients foes with a mesmerizing chant)";
        character37.requests = "Maps of uncharted islands, legendary rums, and tales of the ocean's secrets";
        character37.favoriteEnemy = "The navy admirals who seek to end her reign on the high seas";
        character37.enemyName = "Admiral Garrick the Ironfist";
        character37.enemyDescription = "A relentless navy commander with a personal vendetta against Isabela and her crew";
        character37.killLine = "To Davy Jones' locker with ye!";
        character37.worldTitle = "The Shattered Archipelago";
        character37.worldActualName = "Pirates 1";
        character37.worldStory = "Gather 'round, apprentice, for the tale of the Shattered Archipelago is one of waves and whispers. Isabela the Seafarer, captain of the Siren's Call, was ensnared by a tempest conjured by the Sea Witch's wrath. " +
        "Trapped within a vortex, Isabela's spirit is bound to the Eye of the Storm. To free her, you must retrieve the Five Pieces of the Stormbreaker Talisman. " +
        "Prepare to face the sea's most ruthless marauders and the Witch's monstrosities. Each piece will test your mettle on land and sea. Rally your courage, for Isabela's cunning and blade are key in our crusade to safeguard our realm";


        Character character38 = heroData.data[38];

        heroIdCount = heroIdCount + 1;
        character38.heroId = heroIdCount;
        character38.characterName = "Captain Eduardo Blacktide";
        character38.age = 33;
        character38.era = "Age of Corsairs";
        character38.cost = 5000;
        character38.characterClass = CharacterClass.Warrior;
        character38.symbol = "A silver kraken enveloping a globe";
        character38.health = 120;
        character38.strength = 16;
        character38.dexterity = 14;
        character38.intelligence = 18;
        character38.wisdom = 15;
        character38.charisma = 19;
        character38.defensePower = 13;
        character38.speed = 15;
        character38.magicPower = 8;
        character38.criticalHitChance = 10;
        character38.criticalHitDamage = 30;
        character38.accuracy = 17;
        character38.appearance = "Eduardo Blacktide stands proudly, a figure of authority and fearlessness, adorned in his privateer's garb";

        character38.backstory = "Eduardo was a decorated naval officer before he turned his back on the crown for a life of adventure";
        character38.personality = "Charismatic and bold, Blacktide commands respect and loyalty from his crew and instills fear in his adversaries";
        character38.hobbiesAndInterests = "Eduardo has a penchant for collecting exotic weapons and studying ancient sea legends";
        character38.moralAlignment = "neutral good";
        character38.flawsAndWeaknesses = "His sense of honor sometimes puts him at odds with the more cutthroat elements of piracy";
        character38.strengthsAndPositiveTraits = "Expert navigator, skilled duelist, and possesses an uncanny ability to anticipate his opponent's moves";
        character38.personalGoals = "To locate the fabled Sunken City and its untold riches";
        character38.location = "Most often found on the deck of his ship, The Marauder's Destiny, or frequenting the harbors of forgotten isles";
        character38.introductoryDialogue = "They call me Blacktide. I've sailed through storms men dare not speak of. What adventure brings you to my deck?";
        character38.attackLine = "Ready the cannons and steel your nerves, men! Victory or Valhalla!";
        character38.equipment = "Enchanted cutlass (2000 gold), reinforced leather coat (750 gold), captain's tricorne hat (500 gold)";
        character38.specialPowers = "Ocean's Grasp (can control sea currents), Ghost Ship (renders his ship invisible), Tempest Call (conjures a localized storm)";
        character38.requests = "Ancient charts, mystical trinkets of the deep, and the bravest of hearts";
        character38.favoriteEnemy = "The leviathans of the deep, the true test of any sailor";
        character38.enemyName = "Admiral Vincent Hightide";
        character38.enemyDescription = "A relentless royal admiral determined to see Blacktide hang from the gallows";
        character38.killLine = "May the abyss claim ye, for the sea has no mercy for the likes of ye";
        character38.worldTitle = "The Lost Isles";
        character38.worldActualName = "Pirates 2";
        character38.worldStory = "Listen closely, apprentice, as I unveil the lore of The Lost Isles. Captain Eduardo Blacktide, the dread privateer, fell prey to a vengeful sea hag's curse. She bound his spirit to an eternal tempest, trapped within a phantom ship that sails The Lost Isles' spectral waters. " +
        "Only by assembling the five fragments of the Stormforged Amulet can the curse be lifted. To reclaim each piece, you'll wage battles against notorious buccaneers and the hag's own twisted creations. " +
        "Prepare yourself, for to rescue Blacktide is to recover a fierce ally in our world-saving quest. Each fragment lies hidden, guarded by peril, so brace for combat most fierce, young apprentice";






        Character character39 = heroData.data[39];

        heroIdCount = heroIdCount + 1;
        character39.heroId = heroIdCount;
        character39.characterName = "Thorne 'The Fox' Redwood";
        character39.age = 31;
        character39.era = "Era of Shadows";
        character39.cost = 6000;
        character39.characterClass = CharacterClass.Warrior;
        character39.symbol = "A silver fox enveloped in shadow";
        character39.health = 110;
        character39.strength = 14;
        character39.dexterity = 20;
        character39.intelligence = 22;
        character39.wisdom = 19;
        character39.charisma = 18;
        character39.defensePower = 11;
        character39.speed = 20;
        character39.magicPower = 5;
        character39.criticalHitChance = 15;
        character39.criticalHitDamage = 25;
        character39.accuracy = 19;
        character39.appearance = "Thorne 'The Fox' Redwood, with his sharp eyes and dapper attire, exudes a confident air";

        character39.backstory = "Once a reputable businessman, Thorne's life took a turn when he discovered the thrill of the heist";
        character39.personality = "Charming yet enigmatic, Redwood is a gentleman by day and a phantom by night";
        character39.hobbiesAndInterests = "Expert in antique appraisals, aficionado of fine art heists";
        character39.moralAlignment = "Chaotic neutral";
        character39.flawsAndWeaknesses = "Overconfidence often leads him into perilous situations";
        character39.strengthsAndPositiveTraits = "Master of disguise, unparalleled agility, strategic thinker";
        character39.personalGoals = "To pull off the greatest heist of the century, outsmarting the city's elite";
        character39.location = "Can be found mingling at high society gatherings or in the shadows of the urban underbelly";
        character39.introductoryDialogue = "The name’s Redwood, but you can call me The Fox. What's your game?";
        character39.attackLine = "Like a shadow in the night, I strike where least expected";
        character39.equipment = "Enchanted lock picks (1000 gold), grappling hook (500 gold), shadow cloak (1200 gold)";
        character39.specialPowers = "Shadowmeld (becomes unseen in darkness), Whisperwind (silent movement), Mind's Eye (sees through illusions)";
        character39.requests = "Rare artifacts, security blueprints, silent partners in crime";
        character39.favoriteEnemy = "Overconfident guards and rival thieves";
        character39.enemyName = "Inspector Helena Grey";
        character39.enemyDescription = "A tenacious law enforcer who's made it her life's mission to catch The Fox";
        character39.killLine = "In the art of thievery, silence is the final word";
        character39.worldTitle = "The Heist on High";
        character39.worldActualName = "Heist 1";
        character39.worldStory = "Gather 'round, apprentice, and heed the tale of Thorne 'The Fox' Redwood, the master thief who outwitted the most fortified vault in Heist 1. Trapped within his own perfect crime, a spell gone awry has ensnared him in an endless loop of the heist, unable to escape. " +
        "Five unique treasures, each sealed away and shrouded in enigma, hold the key to breaking his cycle. Steel yourself for encounters with crafty security mages and rival bandits alike. " +
        "Your bravery to face these trials and liberate Redwood is crucial, for his skills will aid us greatly. Let your courage shine through the darkest of escapades";


        Character character40 = heroData.data[40];

        heroIdCount = heroIdCount + 1;
        character40.heroId = heroIdCount;
        character40.characterName = "Julian 'The Strategist' Vale";
        character40.age = 35;
        character40.era = "Era of Sophistication";
        character40.cost = 7500;
        character40.characterClass = CharacterClass.Warrior;
        character40.symbol = "A chess knight surrounded by a laurel wreath";
        character40.health = 100;
        character40.strength = 12;
        character40.dexterity = 18;
        character40.intelligence = 25;
        character40.wisdom = 21;
        character40.charisma = 24;
        character40.defensePower = 10;
        character40.speed = 16;
        character40.magicPower = 8;
        character40.criticalHitChance = 10;
        character40.criticalHitDamage = 20;
        character40.accuracy = 22;
        character40.appearance = "Julian Vale commands any room with his impeccable style and piercing gaze";

        character40.backstory = "Hailing from a long line of tacticians, Julian turned his strategic acumen to the art of the heist";
        character40.personality = "Silver-tongued and quick-witted, Vale can negotiate or outmaneuver any foe";
        character40.hobbiesAndInterests = "Enjoys high-stakes games of chance and strategic board games";
        character40.moralAlignment = "Lawful neutral";
        character40.flawsAndWeaknesses = "His analytical nature sometimes leaves him blind to emotional pleas";
        character40.strengthsAndPositiveTraits = "Unrivaled negotiation skills, excellent planner, always two steps ahead";
        character40.personalGoals = "To pull off the greatest heist that ensures peace and prosperity";
        character40.location = "Often found in the shadowy corners of heist planning rooms";
        character40.introductoryDialogue = "Strategy, my friend, is an art form I have mastered. What heist shall we plan next?";
        character40.attackLine = "Checkmate! Your move was anticipated long before it was made";
        character40.equipment = "Diplomatic seal (2000 gold), encrypted message scrolls (800 gold), intelligence network pass (1500 gold)";
        character40.specialPowers = "Persuasion Aura (sways enemy decisions), Forethought (predicts enemy moves), Alliance Bond (strengthens team cohesion)";
        character40.requests = "Confidential information, political leverage, rare artifacts";
        character40.favoriteEnemy = "Corrupt magnates and rival strategists";
        character40.enemyName = "Mara 'The Iron Whisperer' Sol";
        character40.enemyDescription = "A ruthless heist adversary known for her undetectable infiltrations";
        character40.killLine = "In the grand game of power, only the cunning survive";
        character40.worldTitle = "The Shadow Network";
        character40.worldActualName = "Heist";
        character40.worldStory = "Gather close, apprentice. In the world of shadows and whispers, our master strategist, Julian 'The Strategist' Vale, is trapped in a never-ending cycle of deception and mind games. " +
        "Five elusive artifacts of immense power are scattered across this world, each guarded by cunning masterminds and their legion of operatives. " +
        "Vale's release is paramount, as his strategic mind holds the key to turning the tides in our favor. You must brave the intricate plots and maze of secrets to recover the artifacts, overcome the puppeteers of this dark world, and release Vale from his perpetual gambit.";


        Character character41 = heroData.data[41];

        heroIdCount = heroIdCount + 1;
        character41.heroId = heroIdCount;
        character41.characterName = "Nathan 'The Visionary' Pierce";
        character41.age = 30;
        character41.era = "Era of Progress";
        character41.cost = 9000;
        character41.characterClass = CharacterClass.Warrior;
        character41.symbol = "A radiant lightbulb over a city skyline";
        character41.health = 100;
        character41.strength = 14;
        character41.dexterity = 20;
        character41.intelligence = 27;
        character41.wisdom = 22;
        character41.charisma = 23;
        character41.defensePower = 12;
        character41.speed = 18;
        character41.magicPower = 0; // Nathan is a man of science and innovation, not magic.
        character41.criticalHitChance = 15;
        character41.criticalHitDamage = 25;
        character41.accuracy = 20;
        character41.appearance = "Nathan Pierce exudes confidence, with a keen eye always scanning for the next big idea";

        character41.backstory = "Born into a bustling metropolis, Nathan rose from modest means to become a leading figure in urban development";
        character41.personality = "Charismatic and forward-thinking, Nathan can inspire and lead with his groundbreaking visions";
        character41.hobbiesAndInterests = "Urban exploration and technological tinkering";
        character41.moralAlignment = "Neutral good";
        character41.flawsAndWeaknesses = "Overly ambitious, sometimes to a fault";
        character41.strengthsAndPositiveTraits = "Creative visionary, persuasive communicator, technological prowess";
        character41.personalGoals = "To revolutionize the city's infrastructure and improve the lives of its citizens";
        character41.location = "Usually in his high-rise office or inspecting new sites for development";
        character41.introductoryDialogue = "The future is not set; it's woven by our own ambitions. Let's craft it to perfection, shall we?";
        character41.attackLine = "Behold the power of innovation!";
        character41.equipment = "Holographic blueprint projector (3000 gold), toolkit for the modern innovator (2500 gold), prototype gadgets (2000 gold)";
        character41.specialPowers = "Ingenious Blueprint (crafts traps and gadgets), Inspirational Speech (boosts ally morale), Technological Overload (disables enemy tech)";
        character41.requests = "Innovative materials, skilled labor, investor relations";
        character41.favoriteEnemy = "Luddite rebels and rival entrepreneurs";
        character41.enemyName = "Eva 'The Traditionalist' Moreno";
        character41.enemyDescription = "An industrial tycoon who aims to keep the city in the past";
        character41.killLine = "A new dawn awaits, beyond the shadows of outdated ideals";
        character41.worldTitle = "The City of Tomorrow";
        character41.worldActualName = "City2";
        character41.worldStory = "Listen closely, apprentice. In the ever-evolving landscape of City2, our visionary, Nathan 'The Visionary' Pierce, is caught in a web of corporate espionage and innovation warfare. " +
        "To secure his release and harness his expertise for our crusade, we must locate five key innovations, each hidden away and fiercely guarded by reactionary forces. " +
        "With every foe dispatched and each boss vanquished, we inch closer to liberating Nathan and claiming the technological marvels he's prepared for the world's awakening.";

        Character character42 = heroData.data[42];

        heroIdCount = heroIdCount + 1;
        character42.heroId = heroIdCount;
        character42.characterName = "Rico 'The Pathfinder' Vega";
        character42.age = 34;
        character42.era = "Age of Discovery";
        character42.cost = 12000;
        character42.characterClass = CharacterClass.Explorer;
        character42.symbol = "A compass superimposed on a map";
        character42.health = 110;
        character42.strength = 18;
        character42.dexterity = 22;
        character42.intelligence = 24;
        character42.wisdom = 19;
        character42.charisma = 21;
        character42.defensePower = 16;
        character42.speed = 20;
        character42.magicPower = 5; // Minor magical abilities for navigating.
        character42.criticalHitChance = 20;
        character42.criticalHitDamage = 30;
        character42.accuracy = 23;
        character42.appearance = "Rico stands confident, a rugged look with piercing eyes, always ready for the next adventure";

        character42.backstory = "Raised in the wilds, learned from the land, Rico became a legendary guide known to chart paths where none existed";
        character42.personality = "Resourceful and fearless, always a step ahead";
        character42.hobbiesAndInterests = "Mapping uncharted territories, collecting rare artifacts";
        character42.moralAlignment = "Chaotic good";
        character42.flawsAndWeaknesses = "Often lone wolf, struggles with authority";
        character42.strengthsAndPositiveTraits = "Master navigator, survival expert, quick reflexes";
        character42.personalGoals = "To discover a passage to a mythical lost city";
        character42.location = "Trekking through dangerous terrains or plotting routes in his study";
        character42.introductoryDialogue = "Every journey is a chance to change history. Let's carve our names into the annals of exploration";
        character42.attackLine = "Uncharted trails await us!";
        character42.equipment = "Custom-crafted flintlock pistol (3500 gold), leather-bound explorer's journal (2500 gold), survival gear (3000 gold)";
        character42.specialPowers = "Pathfinder's Intuition (reveals shortcuts), Treacherous Terrain (traps enemies), Ancient Wisdom (deciphers secrets)";
        character42.requests = "Maps of the unknown, exotic equipment, daring souls";
        character42.favoriteEnemy = "Greedy treasure hunters and unscrupulous explorers";
        character42.enemyName = "Carmen 'The Marauder' Black";
        character42.enemyDescription = "An infamous plunderer seeking to exploit the secrets Rico uncovers";
        character42.killLine = "Your path ends here, away from the treasures that rightfully belong to history";
        character42.worldTitle = "The Uncharted Isles";
        character42.worldActualName = "Pirates4";
        character42.worldStory = "Gather around, young apprentice. In the treacherous waters of Pirates4, our intrepid explorer, Rico 'The Pathfinder' Vega, is imprisoned by a cabal of corrupt cartographers and greedy plunderers. " +
        "To free him and gain his invaluable expertise, we must locate five ancient artifacts, each hidden and guarded by the most dangerous buccaneers. " +
        "Each victory over these swashbucklers brings us closer to reclaiming Rico and the secrets of the ancient world he has promised to share with us.";



        Character character43 = heroData.data[43];

        heroIdCount = heroIdCount + 1;
        character43.heroId = heroIdCount;
        character43.characterName = "Axel 'The Sentinel' Storm";
        character43.age = 38;
        character43.era = "Modern Warfare";
        character43.cost = 15000;
        character43.characterClass = CharacterClass.Warrior;
        character43.symbol = "Two crossed rifles behind a shield";
        character43.health = 130;
        character43.strength = 22;
        character43.dexterity = 19;
        character43.intelligence = 20;
        character43.wisdom = 17;
        character43.charisma = 15;
        character43.defensePower = 25;
        character43.speed = 17;
        character43.magicPower = 0; // None, relies on weaponry and tactics.
        character43.criticalHitChance = 15;
        character43.criticalHitDamage = 35;
        character43.accuracy = 28;
        character43.appearance = "Axel stands as a pillar of strength, unwavering, with a determined gaze fixed on his mission";

        character43.backstory = "A career military man, Axel became a legend for his strategic prowess and leadership in combat";
        character43.personality = "Stoic, disciplined, commands respect";
        character43.hobbiesAndInterests = "Tactical simulations, collecting military memorabilia";
        character43.moralAlignment = "Lawful neutral";
        character43.flawsAndWeaknesses = "Can be inflexible, has a strict code of honor";
        character43.strengthsAndPositiveTraits = "Leadership, tactical genius, physically imposing";
        character43.personalGoals = "To secure peace in volatile regions through superior strategy";
        character43.location = "Commanding operations in the field or planning missions at HQ";
        character43.introductoryDialogue = "War isn't about heroics. It's about doing what's necessary, no matter the cost";
        character43.attackLine = "Engage the enemy! Leave no one behind!";
        character43.equipment = "Custom assault rifle (4500 gold), reinforced tactical armor (5000 gold), satellite uplink device (3000 gold)";
        character43.specialPowers = "Tactical Overdrive (boosts squad's effectiveness), Iron Will (resistance to mental attacks), Recon Mastery (reveals enemy positions)";
        character43.requests = "Intelligence reports, cutting-edge gear, elite recruits";
        character43.favoriteEnemy = "Insurgents and rogue agents";
        character43.enemyName = "Ivan 'The Warlord' Drago";
        character43.enemyDescription = "A renegade operative turned mercenary, seeking to topple governments for profit";
        character43.killLine = "Mission accomplished, target neutralized";
        character43.worldTitle = "The Battlefield";
        character43.worldActualName = "BattleRoyale3";
        character43.worldStory = "Apprentice, listen well. Our mighty warrior, Axel 'The Sentinel' Storm, has been ambushed and is now trapped within the war-torn realm of BattleRoyale3. " +
        "His survival and our triumph rely on securing five strategic points, each fiercely guarded by enemy factions. " +
        "We must conquer these outposts, defeat the adversaries, and rescue Axel, for his command is vital in our quest to maintain balance in the world.";


        Character character44 = heroData.data[44];

        heroIdCount = heroIdCount + 1;
        character44.heroId = heroIdCount;
        character44.characterName = "Vigil 'The Guardian' Lightbearer";
        character44.age = 42;
        character44.era = "Ancient Mystics";
        character44.cost = 16000;
        character44.characterClass = CharacterClass.Paladin;
        character44.symbol = "A beacon shining over a fortress";
        character44.health = 145;
        character44.strength = 24;
        character44.dexterity = 18;
        character44.intelligence = 22;
        character44.wisdom = 25;
        character44.charisma = 20;
        character44.defensePower = 30;
        character44.speed = 15;
        character44.magicPower = 40; // Adept in holy magic.
        character44.criticalHitChance = 20;
        character44.criticalHitDamage = 30;
        character44.accuracy = 26;
        character44.appearance = "Enshrouded in gleaming green armor, Vigil stands as a beacon of hope";

        character44.backstory = "Raised in the sacred Order of the Light, Vigil was anointed as a Paladin to protect the realms from darkness";
        character44.personality = "Noble, compassionate, unwavering in his convictions";
        character44.hobbiesAndInterests = "Studying ancient scriptures, aiding the less fortunate";
        character44.moralAlignment = "Lawful good";
        character44.flawsAndWeaknesses = "Sometimes overly trusting, bound by the code of chivalry";
        character44.strengthsAndPositiveTraits = "Courageous, highly skilled in combat and healing magic";
        character44.personalGoals = "To uphold justice and safeguard all realms from evil";
        character44.location = "Patrolling the borders of the kingdom or kneeling in prayer in the cathedral";
        character44.introductoryDialogue = "Evil thrives when good folk do nothing. I shall let my actions be the Light’s decree";
        character44.attackLine = "By the Light, be cleansed!";
        character44.equipment = "Blessed broadsword (6000 gold), enchanted full plate armor (7000 gold), sacred amulet (1000 gold)";
        character44.specialPowers = "Divine Shield (invulnerability for a short period), Healing Aura (restores health to allies), Light’s Judgement (massive holy damage to enemies)";
        character44.requests = "Holy relics, rare tomes of ancient lore, recruits for the Order";
        character44.favoriteEnemy = "Necromancers and creatures of the dark";
        character44.enemyName = "Malik 'The Shadow' Darkweaver";
        character44.enemyDescription = "A former member of the Order turned heretic, now wields dark sorcery to bend the will of others";
        character44.killLine = "May the Light have mercy on your soul";
        character44.worldTitle = "The Sanctified Realms";
        character44.worldActualName = "Knights2";
        character44.worldStory = "Apprentice, heed the tale of Vigil 'The Guardian' Lightbearer, ensnared by a treacherous spell in the Sanctified Realms of Knights2. " +
        "In this land, darkness has veiled the five hallowed sanctuaries. To restore Vigil's freedom and the realm's sanctity, we must reclaim these sacred grounds. " +
        "Arduous battles await against corrupted knights and the dark minions they command. Each victory brings us closer to the artifacts needed to break the spell and ally Vigil in our grand design.";

        Character character45 = heroData.data[45];

        heroIdCount = heroIdCount + 1;
        character45.heroId = heroIdCount;
        character45.characterName = "Rolan 'Swiftwind' Thorne";
        character45.age = 29;
        character45.era = "Age of Strife";
        character45.cost = 12000;
        character45.characterClass = CharacterClass.Rogue;
        character45.symbol = "A swift red hawk in flight";
        character45.health = 110;
        character45.strength = 18;
        character45.dexterity = 28;
        character45.intelligence = 20;
        character45.wisdom = 17;
        character45.charisma = 22;
        character45.defensePower = 15;
        character45.speed = 30; // Exceptionally fast and agile.
        character45.magicPower = 5; // Limited magical affinity.
        character45.criticalHitChance = 25;
        character45.criticalHitDamage = 35;
        character45.accuracy = 27;
        character45.appearance = "With piercing eyes and a confident stance, Rolan exudes the charm and danger of the shadows he calls home";

        character45.backstory = "Born to a band of traveling performers, Rolan learned the arts of stealth and deception early on";
        character45.personality = "Charming, witty, with a penchant for trouble";
        character45.hobbiesAndInterests = "Collecting rare artifacts, high-stakes gambling";
        character45.moralAlignment = "Chaotic neutral";
        character45.flawsAndWeaknesses = "Overconfident, has a notorious reputation that often precedes him";
        character45.strengthsAndPositiveTraits = "Master of stealth, unparalleled agility, sharp intellect";
        character45.personalGoals = "To pull off the greatest heist known to man and woman";
        character45.location = "Lurking in the shadowy corners of taverns or on the rooftops surveying his next target";
        character45.introductoryDialogue = "If it's wealth and adventure you seek, I'm the partner you need";
        character45.attackLine = "They'll never see it coming";
        character45.equipment = "Dual daggers (each 3000 gold), shadow cloak (2000 gold), lock-picking kit (1000 gold)";
        character45.specialPowers = "Shadowmeld (become nearly invisible), Quick Slash (rapid strikes), Mark of the Thief (enchants an item to return to him)";
        character45.requests = "Maps to hidden treasures, invitations to exclusive gatherings";
        character45.favoriteEnemy = "Arrogant nobles and corrupt officials";
        character45.enemyName = "Duke 'Ironfist' Vandemar";
        character45.enemyDescription = "A ruthless tyrant known for his iron grip on the city and its underground";
        character45.killLine = "Let's make this quick and quiet";
        character45.worldTitle = "The Thieves' Gambit";
        character45.worldActualName = "City3";
        character45.worldStory = "Apprentice, learn of Rolan 'Swiftwind' Thorne, the rogue ensnared in the bustling world of City3. " +
        "A labyrinth of intrigue and danger, this realm is home to the coveted Jewel of Shadows. " +
        "To free Rolan and enlist his skills, we must navigate the treacherous underbelly, facing bandit kings and shadow guilds. " +
        "Each encounter brings us closer to the Jewel, the key to breaking the enchantment binding our potential ally.";

        Character character46 = heroData.data[46];

        heroIdCount = heroIdCount + 1;
        character46.heroId = heroIdCount;
        character46.characterName = "Kael 'Ironheart' Arden";
        character46.age = 34;
        character46.era = "Era of Turmoil";
        character46.cost = 15000;
        character46.characterClass = CharacterClass.Warrior;
        character46.symbol = "A stoic mountain, unyielding and proud";
        character46.health = 150;
        character46.strength = 25;
        character46.dexterity = 14;
        character46.intelligence = 16;
        character46.wisdom = 12;
        character46.charisma = 19;
        character46.defensePower = 30;
        character46.speed = 20; // Battle-hardened and resilient.
        character46.magicPower = 0; // No magical affinity.
        character46.criticalHitChance = 20;
        character46.criticalHitDamage = 40;
        character46.accuracy = 25;
        character46.appearance = "Kael stands tall with a commanding presence, his eyes reflecting a battlefield's resolve";

        character46.backstory = "Raised in the highlands of the Mourning Peaks, Kael was born into a clan of legendary warriors";
        character46.personality = "Stoic, commanding, with an unshakeable sense of honor";
        character46.hobbiesAndInterests = "Blacksmithing, strategizing battle plans";
        character46.moralAlignment = "Lawful good";
        character46.flawsAndWeaknesses = "Rigid in his ways, struggles to adapt to deceit";
        character46.strengthsAndPositiveTraits = "Unmatched prowess in combat, natural leadership, indomitable spirit";
        character46.personalGoals = "To unite the clans and restore order to the war-torn lands";
        character46.location = "Training in the highland barracks or leading his troops into battle";
        character46.introductoryDialogue = "Stand with me, and we shall bring peace to these lands";
        character46.attackLine = "For the honor of the Arden clan!";
        character46.equipment = "Greatsword of Valor (5000 gold), shield of the Ancients (4000 gold), full plate armor (6000 gold)";
        character46.specialPowers = "Berserker Rage (increased damage), Shield Wall (defense buff), War Cry (boosts allies' morale)";
        character46.requests = "Volunteers for the great campaign, messages to allied clans";
        character46.favoriteEnemy = "The deceitful marauders of the lowlands";
        character46.enemyName = "Vorgar 'The Shadow' Malakar";
        character46.enemyDescription = "A cunning warlord who thrives in chaos and discord, seeking to divide and conquer";
        character46.killLine = "May your spirit find the honor in death that you lacked in life";
        character46.worldTitle = "The Clan's Reckoning";
        character46.worldActualName = "Knights1";
        character46.worldStory = "Hearken to the tale of Kael 'Ironheart' Arden, the valiant warrior bound by honor in Knights1. " +
        "In a world where noble ideals clash with the harsh realities of war, the Sword of Unity lies hidden, bound by ancient magic. " +
        "To liberate Kael and gain a fierce champion, we must cut through the fog of war, challenging betrayers and false kings alike. " +
        "Each battle fought brings us closer to the Sword, the beacon of hope needed to shatter the chains that hold our steadfast warrior.";




        Character character47 = heroData.data[47];

        heroIdCount = heroIdCount + 1;
        character47.heroId = heroIdCount;
        character47.characterName = "Bjorn 'Stormheart' Eriksson";
        character47.age = 34;
        character47.era = "Era of Conquest";
        character47.cost = 15000;
        character47.characterClass = CharacterClass.Warrior;
        character47.symbol = "Two crossed axes over a stormy sea";
        character47.health = 150;
        character47.strength = 24;
        character47.dexterity = 16;
        character47.intelligence = 14;
        character47.wisdom = 12;
        character47.charisma = 18;
        character47.defensePower = 20;
        character47.speed = 10; // Stoic and steady.
        character47.magicPower = 2; // Limited magical ability, favoring brute strength.
        character47.criticalHitChance = 20;
        character47.criticalHitDamage = 40;
        character47.accuracy = 15;
        character47.appearance = "Bjorn, with his imposing figure and eyes like the stormy sea, carries the presence of an old Nordic saga come to life.";

        character47.backstory = "Hailing from the frozen fjords of the North, Bjorn is a warrior born, son of the chieftain, destined to lead.";
        character47.personality = "Stoic, fierce, with a code of honor that rivals his strength";
        character47.hobbiesAndInterests = "Smithing, sea-faring, and epic poetry";
        character47.moralAlignment = "Lawful neutral";
        character47.flawsAndWeaknesses = "Unyielding pride, struggles with subtlety";
        character47.strengthsAndPositiveTraits = "Exceptional combat skills, leadership, unshakeable courage";
        character47.personalGoals = "To earn a saga's worth of glory and lead his people to prosperity";
        character47.location = "Among the drifts of the northern tundras or leading raids on the longship, 'Serpent's Wake'";
        character47.introductoryDialogue = "'Tis not the sword or axe that wins the war, but the heart behind it.'";
        character47.attackLine = "'For the glory of the Stormheart clan!'";
        character47.equipment = "Great axe (4000 gold), Viking chainmail (3500 gold), round shield (1500 gold)";
        character47.specialPowers = "Berserker's Fury (unleashes a fearsome battle rage), Call of the North (summons winter's chill to weaken foes)";
        character47.requests = "Conquests, worthy adversaries, artifacts of power";
        character47.favoriteEnemy = "Dragons and marauders";
        character47.enemyName = "Gunnar 'Skullsplitter' Olafsson";
        character47.enemyDescription = "A renegade Viking lord known for his cruel raids and defiance of the old ways";
        character47.killLine = "'Join the sagas of old, in death as in life.'";
        character47.worldTitle = "Saga of the Frozen Shores";
        character47.worldActualName = "Vikings2";
        character47.worldStory = "Listen well, apprentice. In the icy realm of Vikings2, our hero Bjorn 'Stormheart' Eriksson is trapped. His spirit calls out across the sea, bound by the ancient Rimefrost Shackles. To release him, you must journey across blizzard-swept mountains and challenge the fiercest warriors. Gather the five Runestones, defeat the local jarls and face the treacherous Gunnar 'Skullsplitter' in combat. Only then can Stormheart be freed to join our cause.";




        Character character48 = heroData.data[48];

        heroIdCount = heroIdCount + 1;
        character48.heroId = heroIdCount;
        character48.characterName = "Edmund 'The Lionheart' Redmaine";
        character48.age = 52;
        character48.era = "The Golden Age";
        character48.cost = 25000;
        character48.characterClass = CharacterClass.Warrior;
        character48.symbol = "A regal lion crowned in gold";
        character48.health = 170; // A seasoned warrior king, robust and battle-hardened.
        character48.strength = 22; // His might is as much political as it is physical.
        character48.dexterity = 15; // Dignified with his movements, each step calculated.
        character48.intelligence = 25; // A brilliant strategist and a wise ruler.
        character48.wisdom = 27; // Decades of rule have sharpened his insights.
        character48.charisma = 30; // His presence commands awe and inspires loyalty.
        character48.defensePower = 20; // The king's guard is never far, his armor forged by master smiths.
        character48.speed = 10; // Not the swiftest, his gait is steady and sure.
        character48.magicPower = 18; // Versed in the arcane arts, a protector of ancient secrets.
        character48.criticalHitChance = 15;
        character48.criticalHitDamage = 25;
        character48.accuracy = 20; // A lifetime of training makes his aim true.
        character48.appearance = "Edmund stands tall, his majestic beard a symbol of his storied reign.";

        character48.backstory = "Ascending to the throne at a young age, Edmund solidified his rule with benevolence and might.";
        character48.personality = "Just and noble, but not without a temper when roused.";
        character48.hobbiesAndInterests = "Royal hunts, overseeing tourneys, patron of the arts.";
        character48.moralAlignment = "Lawful good";
        character48.flawsAndWeaknesses = "His trust in his advisors is sometimes misplaced, his sense of duty can blind him.";
        character48.strengthsAndPositiveTraits = "Unmatched leadership, a unifying figure, a strategic mind.";
        character48.personalGoals = "To leave a legacy that will endure the ages, ensure the prosperity of his kingdom.";
        character48.location = "In the grand halls of his ancestors or on the battlefield leading his knights.";
        character48.introductoryDialogue = "A king is only as noble as the causes he serves.";
        character48.attackLine = "For the glory of the realm!";
        character48.equipment = "Royal greatsword (5000 gold), ceremonial armor (7000 gold), king's scepter (3000 gold)";
        character48.specialPowers = "Royal Decree (boosts ally morale), King's Shield (protective barrier), Ancestral Wisdom (enhances strategic decisions)";
        character48.requests = "Allegiances for his cause, rare artifacts for the crown's collection.";
        character48.favoriteEnemy = "Usurpers to the throne and invaders";
        character48.enemyName = "Morgath 'The Usurper' Blackhand";
        character48.enemyDescription = "A formidable rival who seeks to claim the throne through blood and shadow";
        character48.killLine = "For every son and daughter of this kingdom!";
        character48.worldTitle = "The Reign of Majesty";
        character48.worldActualName = "Empire";
        character48.worldStory = "In the world of Empire, the towering spires and grand castles speak of age-old legacies. " +
        "In this realm, Edmund 'The Lionheart' Redmaine, a king as wise as the ancients, navigates the intricate tapestry of royal duty and destiny. " +
        "Embarking on a quest within these lands, we encounter loyal vassals and treacherous plots, all under the watchful gaze of the king. " +
        "The crown's weight is heavy, the throne's reach far; join in the king’s noble quest for peace and prosperity.";


        Character character49 = heroData.data[49];

        heroIdCount = heroIdCount + 1;
        character49.heroId = heroIdCount;
        character49.characterName = "Edmund 'Oakheart' Bracken";
        character49.age = 47;
        character49.era = "Era of Enlightenment";
        character49.cost = 8500;
        character49.characterClass = CharacterClass.Druid;
        character49.symbol = "A sturdy oak with deep roots";
        character49.health = 135;
        character49.strength = 16;
        character49.dexterity = 15;
        character49.intelligence = 24;
        character49.wisdom = 26;
        character49.charisma = 18;
        character49.defensePower = 22;
        character49.speed = 12; // Not the fastest, but steadfast.
        character49.magicPower = 30; // A formidable force of nature.
        character49.criticalHitChance = 20;
        character49.criticalHitDamage = 40;
        character49.accuracy = 18;
        character49.appearance = "Edmund stands with the noble presence of the forest he protects; his eyes, wise and knowing.";

        character49.backstory = "Raised by the secretive order of the Green Circle, Edmund became a guardian of the ancient groves.";
        character49.personality = "Patient, speaks slowly but with purpose, deeply connected to the earth.";
        character49.hobbiesAndInterests = "Tending to sacred groves, meditating under the elder trees, communicating with forest spirits.";
        character49.moralAlignment = "Neutral good";
        character49.flawsAndWeaknesses = "Reluctant to change, rooted in tradition, sometimes too trusting of the natural order.";
        character49.strengthsAndPositiveTraits = "Deeply connected to nature, wise, a healer and protector.";
        character49.personalGoals = "To safeguard the ancient groves and all woodland creatures within.";
        character49.location = "Deep within the Whispering Woods, where the canopy sings with the old magic.";
        character49.introductoryDialogue = "You seek wisdom... you have come to the right place, but it is earned, not given.";
        character49.attackLine = "By the power of the ancient oaks!";
        character49.equipment = "Staff of Rhythms (3000 gold), robes of the Green Circle (2000 gold), herbalist's pouch (1000 gold).";
        character49.specialPowers = "Nature's Grasp (entangling roots), Spirit of the Bear (strength enhancement), Voice of the Forest (communicate with beasts and plants).";
        character49.requests = "Rare seeds, tomes of ancient lore, reagents for rituals.";
        character49.favoriteEnemy = "Those who would defile nature.";
        character49.enemyName = "Morgath the Defiler";
        character49.enemyDescription = "A warlock known for corrupting the land with dark magic.";
        character49.killLine = "Let the wild reclaim you.";
        character49.worldTitle = "The Whispering Woods";
        character49.worldActualName = "Nature";
        character49.worldStory = "Apprentice, hear the tale of Edmund 'Oakheart' Bracken, the stalwart druid bound by roots to Nature. " +
        "Within the heart of the Whispering Woods lies the Life Seed, an artifact of pure growth and restoration. " +
        "To free Edmund, we must delve into the woods' deepest secrets, confront corrupted creatures, and face the treacherous Morgath. " +
        "With every step, the Life Seed pulses with vitality, a beacon of hope in our quest to release the druid and harness his mastery over nature.";


        Character character50 = heroData.data[50];

        heroIdCount = heroIdCount + 1;
        character50.heroId = heroIdCount;
       character50.characterName = "Elara 'Dawnbringer' Sunshield";
        character50.age = 27;
        character50.era = "Era of Enlightenment";
        character50.cost = 15000;
        character50.characterClass = CharacterClass.Paladin;
        character50.symbol = "A radiant sunburst with a sword";
        character50.health = 135; // A resilient warrior of light.
        character50.strength = 23; // Formidable in battle.
        character50.dexterity = 16; // Solid, but prefers power over speed.
        character50.intelligence = 19; // Wise in the ways of her order.
        character50.wisdom = 21; // Enlightened by her faith.
        character50.charisma = 24; // Inspires those around her.
        character50.defensePower = 20; // Cloaked in holy armor.
        character50.speed = 15; // Deliberate and purposeful.
        character50.magicPower = 18; // Wields divine magic.
        character50.criticalHitChance = 15;
        character50.criticalHitDamage = 30;
        character50.accuracy = 22; // Strikes with divine precision.
        character50.appearance = "Elara's presence is commanding, with a gaze as piercing as the dawn.";

        character50.backstory = "Born into nobility, Elara chose the path of the divine warrior to lead her people.";
        character50.personality = "Benevolent and just, with an unshakeable moral compass.";
        character50.hobbiesAndInterests = "Studying ancient texts, engaging in diplomatic missions.";
        character50.moralAlignment = "Lawful good";
        character50.flawsAndWeaknesses = "Bears the weight of leadership, sometimes to a fault.";
        character50.strengthsAndPositiveTraits = "Charismatic leader, skilled in combat and diplomacy, a beacon of hope.";
        character50.personalGoals = "To unite the fractured kingdoms under a banner of peace and prosperity.";
        character50.location = "The grand halls of the Sunshield Keep or on the frontlines of battle.";
        character50.introductoryDialogue = "The light shall guide us through darkest times. Will you follow?";
        character50.attackLine = "By the dawn, be vanquished!";
        character50.equipment = "Sunforged longsword (5000 gold), crest shield (3000 gold), sanctified armor (5000 gold)";
        character50.specialPowers = "Radiant Strike (blinding light and damage), Shield of Faith (protective barrier), Healing Aura (restores health to allies)";
        character50.requests = "Relics of the Light, sacred tomes.";
        character50.favoriteEnemy = "Forces of darkness, those who sow chaos and despair.";
        character50.enemyName = "Maldrax 'The Shadowveil'";
        character50.enemyDescription = "A warlock draped in darkness, seeking to extinguish the light.";
        character50.killLine = "May the light reclaim you.";
        character50.worldTitle = "The Crusade of the Sunshield";
        character50.worldActualName = "Knights1";
        character50.worldStory = "Elara 'Dawnbringer' Sunshield stands as the bastion of hope. " +
        "Against a backdrop of strife, her quest for unity is the kingdom's last stand against division. " +
        "Join her crusade, restore the fractured lands, and become part of a legend that will shine for the ages.";




        Character character51 = heroData.data[51];

        heroIdCount = heroIdCount + 1;
        character51.heroId = heroIdCount;
        character51.characterName = "Sir Aldric 'The Stoic' Blackheart";
        character51.age = 37;
        character51.era = "Era of Legends";
        character51.cost = 15000;
        character51.characterClass = CharacterClass.Knight;
        character51.symbol = "A black heart pierced by a silver sword";
        character51.health = 140;
        character51.strength = 25;
        character51.dexterity = 16;
        character51.intelligence = 18;
        character51.wisdom = 21;
        character51.charisma = 19;
        character51.defensePower = 30; // A bastion of defense.
        character51.speed = 12; // Sacrifices speed for resilience.
        character51.magicPower = 8; // Limited to basic supportive enchantments.
        character51.criticalHitChance = 15;
        character51.criticalHitDamage = 20;
        character51.accuracy = 22;
        character51.appearance = "Clad in his impervious dark armor, Sir Aldric's gaze alone challenges the bravest souls.";

        character51.backstory = "Descended from a line of legendary protectors, Sir Aldric was forged in the fires of duty and honor.";
        character51.personality = "Unyielding, disciplined, with a deeply ingrained sense of justice.";
        character51.hobbiesAndInterests = "Honing his combat skills, protecting the weak, participating in tournaments.";
        character51.moralAlignment = "Lawful good";
        character51.flawsAndWeaknesses = "Can be rigid in his views, struggles with adaptability, his sense of duty often leads to self-sacrifice.";
        character51.strengthsAndPositiveTraits = "Unmatched in combat, a leader by nature, possesses unwavering loyalty.";
        character51.personalGoals = "To defend his kingdom from any threat, no matter the odds.";
        character51.location = "Standing vigil before the kingdom's Great Hall, a beacon of hope and strength.";
        character51.introductoryDialogue = "In the face of darkness, my blade shall be the light.";
        character51.attackLine = "For honor, for glory, charge!";
        character51.equipment = "Enchanted broadsword (5000 gold), full suit of ancestral armor (7000 gold), shield of the sentinel (3000 gold).";
        character51.specialPowers = "Shield Wall (near-impenetrable defense), Wrath of the Virtuous (devastating moral strike), Aura of Protection (buffs allies' defense).";
        character51.requests = "Relics to bolster defenses, new recruits to train, rare metals for armor.";
        character51.favoriteEnemy = "Dark sorcerers and tyrants.";
        character51.enemyName = "Mordak the Soulrender";
        character51.enemyDescription = "A fearsome warlock known for his ruthless campaigns to dominate and subjugate.";
        character51.killLine = "Rest now, your tyranny ends.";
        character51.worldTitle = "The Valiant Stand";
        character51.worldActualName = "Knights1";
        character51.worldStory = "Hearken to the epic saga of Sir Aldric 'The Stoic' Blackheart, a paragon among knights in the realm of Knights1. " +
        "This land, shrouded in legend and dotted with ancient strongholds, faces the encroaching blight of Mordak the Soulrender. " +
        "Join the noble knight in a campaign across besieged fort.";


        Character character52 = heroData.data[52];


        heroIdCount = heroIdCount + 1;
        character52.heroId = heroIdCount;
        character52.characterName = "Eldric 'Greenstride' Farrow";
        character52.age = 27;
        character52.era = "Era of Verdant Mysteries";
        character52.cost = 14000;
        character52.characterClass = CharacterClass.Scout;
        character52.symbol = "An emerald leaf crossed by a silver arrow";
        character52.health = 100;
        character52.strength = 16;
        character52.dexterity = 30; // Remarkably nimble and swift.
        character52.intelligence = 24;
        character52.wisdom = 21;
        character52.charisma = 19;
        character52.defensePower = 10;
        character52.speed = 25; // Fast, perfect for a scout.
        character52.magicPower = 20; // Proficient in nature magic.
        character52.criticalHitChance = 20;
        character52.criticalHitDamage = 40;
        character52.accuracy = 29;
        character52.appearance = "Eldric's eyes, akin to the forest's depths, complement his relaxed yet watchful demeanor.";

        character52.backstory = "Raised by the elusive Woodland Sentinels, Eldric has an intimate knowledge of the forest and its secrets.";
        character52.personality = "Calm, contemplative, with an insatiable curiosity for the natural world";
        character52.hobbiesAndInterests = "Tracking, herbalism, and studying ancient ruins";
        character52.moralAlignment = "Neutral good";
        character52.flawsAndWeaknesses = "Often too trusting of others, struggles with urban environments";
        character52.strengthsAndPositiveTraits = "Exceptional tracker, a keen sense of the environment, and a gentle spirit";
        character52.personalGoals = "To protect the ancient forests and their mysteries from encroaching civilizations";
        character52.location = "Roaming the evergreen thickets or meditating by tranquil streams";
        character52.introductoryDialogue = "The forest speaks to those who listen. What does it tell you, wanderer?";
        character52.attackLine = "Let the silent arrows fly.";
        character52.equipment = "Recurve bow (3500 gold), leather armor (2500 gold), herbalist's pouch (500 gold)";
        character52.specialPowers = "Nature's Whisper (communicates with wildlife), Windfleet (increases movement speed), Heartwood Shield (summons a barrier of thorns)";
        character52.requests = "Rare seeds, historical tomes about the natural world";
        character52.favoriteEnemy = "Defilers of the sacred groves";
        character52.enemyName = "Baron 'Blackbough' Garrick";
        character52.enemyDescription = "A notorious industrialist whose greed threatens to devour the forests";
        character52.killLine = "May the soil claim you back.";
        character52.worldTitle = "The Greenwood Saga";
        character52.worldActualName = "Nature";
        character52.worldStory = "Journey into the saga of Eldric 'Greenstride' Farrow, the scout from the enigmatic realm of Nature. " +
        "Here, the ancient Greenwood stands mighty, holding secrets from time immemorial. " +
        "As we align with Eldric, we venture beneath the canopy's embrace, through thickets and past spirits, towards the Heart of Yggdrasil. " +
        "Only by understanding the whispers of leaves and the songs of streams can we help preserve the balance that Eldric so dearly guards.";

        Character character53 = heroData.data[53];

        heroIdCount = heroIdCount + 1;
        character53.heroId = heroIdCount;
        character53.characterName = "Lia 'Silverwing' Valheart";
        character53.age = 25;
        character53.era = "Era of the Ascendant Order";
        character53.cost = 15000;
        character53.characterClass = CharacterClass.Warrior;
        character53.symbol = "A soaring falcon against a full moon";
        character53.health = 135;
        character53.strength = 23;
        character53.dexterity = 19;
        character53.intelligence = 15;
        character53.wisdom = 14;
        character53.charisma = 20;
        character53.defensePower = 22;
        character53.speed = 17;
        character53.magicPower = 10; // Basic knowledge of battle magic.
        character53.criticalHitChance = 20;
        character53.criticalHitDamage = 40;
        character53.accuracy = 25;
        character53.appearance = "Lia's keen eyes and sturdy posture radiate a noble spirit, unyielding and courageous.";

        character53.backstory = "Hailing from the noble house of Valheart, Lia was knighted for her valor and prowess in battle.";
        character53.personality = "Righteous, bold, with an unshakable sense of justice";
        character53.hobbiesAndInterests = "Jousting, falconry, epic poetry";
        character53.moralAlignment = "Lawful good";
        character53.flawsAndWeaknesses = "Sometimes too rigid in her ideals, struggles with subtlety";
        character53.strengthsAndPositiveTraits = "Strong leadership, skilled in combat, highly disciplined";
        character53.personalGoals = "To bring glory to her house and uphold the highest ideals of knighthood";
        character53.location = "Training in the courtyards of Valheart Keep or leading her squadron in drills";
        character53.introductoryDialogue = "Under my command, victory is more than mere chance; it is certainty.";
        character53.attackLine = "For honor and glory!";
        character53.equipment = "Enchanted longsword (4000 gold), full plate armor (5000 gold), Valheart family shield (2500 gold)";
        character53.specialPowers = "Aegis Call (summons a shield wall), Sky Strike (a falcon aids in her attack), Honor's Might (boosts allies' morale and strength)";
        character53.requests = "Ancient weapons, artifacts of her ancestors";
        character53.favoriteEnemy = "Those who threaten the realm's peace";
        character53.enemyName = "Lord 'Blackvein' Draven";
        character53.enemyDescription = "A disgraced noble who turned to dark sorcery to reclaim his power";
        character53.killLine = "In the name of Valheart, fall!";
        character53.worldTitle = "The Valiant Chronicles";
        character53.worldActualName = "Knights";
        character53.worldStory = "In the chronicles of the Ascendant Order, Lia 'Silverwing' Valheart stands as a paragon of knighthood. " +
        "The realm she protects is a place where chivalry and honor are the pillars of society, and knights are the upholders of justice. " +
        "Join her as she battles to preserve the legacy of her ancestors, facing the dark sorcery that encroaches upon her world.";




        Character character54 = heroData.data[54];

        heroIdCount = heroIdCount + 1;
        character54.heroId = heroIdCount;
        character54.characterName = "Cyrus 'Shadowdancer' Zephyr";
        character54.age = 27;
        character54.era = "Era of the Veiled Alliance";
        character54.cost = 14000;
        character54.characterClass = CharacterClass.Warrior;
        character54.symbol = "A silhouetted figure with twin blades crossed";
        character54.health = 100;
        character54.strength = 16;
        character54.dexterity = 30; // Exceptional agility and reflexes.
        character54.intelligence = 22;
        character54.wisdom = 18;
        character54.charisma = 19;
        character54.defensePower = 12;
        character54.speed = 27; // Master of quick, silent movements.
        character54.magicPower = 12; // Trained in the arcane arts of stealth.
        character54.criticalHitChance = 30; // High precision in striking vital points.
        character54.criticalHitDamage = 40;
        character54.accuracy = 29;
        character54.appearance = "Covered in a shroud of mystery, Cyrus moves with a ghost-like grace, his gaze as sharp as his blades.";

        character54.backstory = "Once a member of an elite assassin's guild, Cyrus now uses his skills for a higher cause.";
        character54.personality = "Calculating, reserved, with an unwavering focus";
        character54.hobbiesAndInterests = "Perfecting his craft, studying ancient assassin tomes";
        character54.moralAlignment = "True neutral";
        character54.flawsAndWeaknesses = "Lone wolf tendencies, distrustful of others";
        character54.strengthsAndPositiveTraits = "Deadly in combat, adept at infiltration, possesses a versatile skill set";
        character54.personalGoals = "To unearth the secrets of the ancient assassins and forge a new destiny";
        character54.location = "In the shadows of the great city or perched high above on the rooftops, ever watchful";
        character54.introductoryDialogue = "Choose your words wisely, for they may be your last.";
        character54.attackLine = "Silence is my ally, and death is my gift.";
        character54.equipment = "Assassin's dual blades (each 4000 gold), shadow garment (3000 gold), poison kit (1000 gold)";
        character54.specialPowers = "Vanish (disappear into the shadows), Venom Strike (a poisoned blade attack), Whisperwind (move silently at high speeds)";
        character54.requests = "Contracts for high-profile targets, rare poisons";
        character54.favoriteEnemy = "Those who flaunt their power and corruption";
        character54.enemyName = "General 'Ironclad' Torn";
        character54.enemyDescription = "A war-hardened general with a reputation for brutality and no tolerance for shadows";
        character54.killLine = "May the shadows embrace you.";
        character54.worldTitle = "The Silent Oath";
        character54.worldActualName = "City2";
        character54.worldStory = "In the world of City2, the Era of the Veiled Alliance reigns, where shadows dictate the flow of power. " +
        "Cyrus 'Shadowdancer' Zephyr, once a weapon of the dark, now seeks redemption by challenging the tyrants he once served. " +
        "Join him in the silent oath, through silent streets and whispered plots, where every step could be a dance with death.";


        Character character55 = heroData.data[55];

        heroIdCount = heroIdCount + 1;
        character55.heroId = heroIdCount;
        character55.characterName = "Lady Seraphina 'Ravenwood' Eldur";
        character55.age = 24;
        character55.era = "Twilight of the Enchanted Realms";
        character55.cost = 16000;
        character55.characterClass = CharacterClass.Warlock;
        character55.symbol = "An elegant raven perched atop a silver crescent moon";
        character55.health = 95;
        character55.strength = 14;
        character55.dexterity = 23; // Graceful and precise in her movements.
        character55.intelligence = 26; // Highly knowledgeable in arcane lore.
        character55.wisdom = 24;
        character55.charisma = 25; // Her presence is as commanding as it is captivating.
        character55.defensePower = 18;
        character55.speed = 20; // Moves with purpose and supernatural swiftness.
        character55.magicPower = 35; // Immense magical capabilities.
        character55.criticalHitChance = 20;
        character55.criticalHitDamage = 30;
        character55.accuracy = 25;
        character55.appearance = "Seraphina is the embodiment of both beauty and power, with eyes that sparkle with arcane energy.";

        character55.backstory = "A noble by birth, Seraphina's true calling was the mastery of the arcane, which she now seeks to use to protect her homeland.";
        character55.personality = "Dignified, compassionate, with an unyielding resolve";
        character55.hobbiesAndInterests = "Researching ancient spells, alchemical gardening";
        character55.moralAlignment = "Lawful good";
        character55.flawsAndWeaknesses = "Unwilling to compromise on her ideals, can be overly protective";
        character55.strengthsAndPositiveTraits = "Exceptional control over magic, a strategist, inspires others";
        character55.personalGoals = "To restore the grandeur of the Enchanted Realms and defend them from darkness";
        character55.location = "In the high towers of her ancestral castle or traveling through the realms, seeking allies";
        character55.introductoryDialogue = "The power of the ancients flows through me. What is it that you seek?";
        character55.attackLine = "Let the arcane truth be revealed!";
        character55.equipment = "Enchanted staff (5000 gold), tome of the ancients (3000 gold), amulet of protection (2000 gold)";
        character55.specialPowers = "Arcane Shield (deflects attacks), Mystic Blast (channel a burst of raw magic), Ether Whisper (communicate across great distances)";
        character55.requests = "Rare ingredients for her spells, tomes of forgotten lore";
        character55.favoriteEnemy = "Those who would use magic for tyranny and destruction";
        character55.enemyName = "Lord Malachai 'The Dread Sorcerer'";
        character55.enemyDescription = "A fallen mage whose thirst for power led him down a dark path, now a threat to all that is good";
        character55.killLine = "May the light of magic cleanse your soul.";
        character55.worldTitle = "Guardian of the Enchanted Realms";
        character55.worldActualName = "Nature";
        character55.worldStory = "Venture forth into the Nature world, where the balance of magic teeters on the brink. " +
        "Lady Seraphina 'Ravenwood' Eldur, guardian of the Enchanted Realms, stands as the beacon against encroaching shadows. " +
        "Ally with her to weave spells of protection and explore lush, mystical landscapes on a quest to preserve the harmony of her world.";


        Character character56 = heroData.data[56];

        heroIdCount = heroIdCount + 1;
        character56.heroId = heroIdCount;
        character56.characterName = "Merlin 'The Sage' Ambrosius";
        character56.age = 73;
        character56.era = "Era of Legends";
        character56.cost = 20000;
        character56.characterClass = CharacterClass.Warrior;
        character56.symbol = "An ancient tome bound in dragon scales";
        character56.health = 85;
        character56.strength = 10; // Relies not on physical strength but on the might of his magic.
        character56.dexterity = 15; // Despite his age, he remains deft with spellcasting.
        character56.intelligence = 30; // His intellect is as vast as the libraries of old.
        character56.wisdom = 32; // Wisest of the wise, his counsel sought by kings and queens.
        character56.charisma = 24; // Commands respect and attention when he speaks.
        character56.defensePower = 20; // His magical barriers are nigh impenetrable.
        character56.speed = 12; // Measured movements, calculated and sure.
        character56.magicPower = 40; // His command over magic is unparalleled.
        character56.criticalHitChance = 18;
        character56.criticalHitDamage = 25;
        character56.accuracy = 22; // His spells rarely miss their mark.
        character56.appearance = "Merlin's presence is imposing, a figure of myth and power wrapped in a cloak of starlight.";

        character56.backstory = "A legend in his own time, Merlin has shaped the course of history with a whisper of magic and a wave of his hand.";
        character56.personality = "Stoic, contemplative, with a spark of mirth in his eyes";
        character56.hobbiesAndInterests = "Astronomy, alchemy, and mentoring young wizards";
        character56.moralAlignment = "Neutral good";
        character56.flawsAndWeaknesses = "Bound by prophecy, at times cryptic and distant";
        character56.strengthsAndPositiveTraits = "Incomparable magical knowledge, foresight, a protective guardian";
        character56.personalGoals = "To maintain the balance of magical forces and prevent the rise of darkness";
        character56.location = "The Enchanted Tower or travelling between worlds on matters of grave importance";
        character56.introductoryDialogue = "I have seen the threads of fate, and they weave a tale most intriguing with your arrival.";
        character56.attackLine = "By the ancient powers, be undone!";
        character56.equipment = "Staff of the Cosmos (6000 gold), Robes of the Archmage (4000 gold), Crystal Orb (2000 gold)";
        character56.specialPowers = "Chronomancy (manipulation of time), Elemental Fury (summon the forces of nature), Mindweave (telepathy and mind control)";
        character56.requests = "Relics of power, lost scrolls of magic";
        character56.favoriteEnemy = "Dark sorcerers and beings of ancient evil";
        character56.enemyName = "Morgana 'The Shadow Queen'";
        character56.enemyDescription = "A sorceress of formidable power, consumed by darkness and bent on domination";
        character56.killLine = "May peace find you in the beyond.";
        character56.worldTitle = "The Grand Sorcerer's Quest";
        character56.worldActualName = "Dungeon2";
        character56.worldStory = "Within the sprawling labyrinths of Dungeon2, Merlin 'The Sage' Ambrosius quests for the Arcane Nexus, " +
        "the heart of magical energy. In this world of both wonder and peril, Merlin seeks brave souls to join him in thwarting " +
        "dark forces that threaten to corrupt the land.";


        Character character57 = heroData.data[57];

        heroIdCount = heroIdCount + 1;
        character57.heroId = heroIdCount;
        character57.characterName = "Dr. Henry 'Dusty Pages' Callahan";
        character57.age = 38;
        character57.era = "Era of Expansion";
        character57.cost = 8000;
        character57.characterClass = CharacterClass.Warrior;
        character57.symbol = "A golden compass, always pointing to the next adventure";
        character57.health = 95;
        character57.strength = 14; // More brain than brawn, but not helpless.
        character57.dexterity = 20; // Nimble fingers for delicate excavations.
        character57.intelligence = 26; // Sharp as the artifacts he uncovers.
        character57.wisdom = 22; // Knows when to fight and when to flee.
        character57.charisma = 19; // Can charm a snake or a saloon crowd.
        character57.defensePower = 12; // Relies more on evasion than armor.
        character57.speed = 18; // Quick on his feet, essential in a gunfight.
        character57.magicPower = 0; // Magic? That's just undiscovered science.
        character57.criticalHitChance = 21;
        character57.criticalHitDamage = 20;
        character57.accuracy = 25; // Rarely misses, whether it's a find or a shot.
        character57.appearance = "Dapper in demeanor, with an air of rugged intelligence and dusty boots.";

        character57.backstory = "From ivy-league to dusty trails, Dr. Callahan left academia to unearth the legends of the Wild West.";
        character57.personality = "Inquisitive, charismatic, a touch of rogue academic";
        character57.hobbiesAndInterests = "Deciphering ancient texts, collecting rare antiquities";
        character57.moralAlignment = "True neutral";
        character57.flawsAndWeaknesses = "Curiosity that can border on obsession";
        character57.strengthsAndPositiveTraits = "Expert knowledge of history, a keen eye for detail";
        character57.personalGoals = "To discover relics that rewrite history";
        character57.location = "Wherever the map's X marks the spot, or at the local tavern trading tales for tips";
        character57.introductoryDialogue = "The truth is hidden just beneath the surface, you just need to know where to look.";
        character57.attackLine = "Stand back, this might get dusty!";
        character57.equipment = "Revolver (2000 gold), adventure satchel (1000 gold), field journal (500 gold)";
        character57.specialPowers = "Historical Insight (uncover hidden paths), Linguist's Lore (decipher ancient languages)";
        character57.requests = "Maps to uncharted territories, rare tomes";
        character57.favoriteEnemy = "Grave robbers and unscrupulous treasure hunters";
        character57.enemyName = "Black Bart 'The Grave Digger'";
        character57.enemyDescription = "Notorious for pillaging sacred sites for profit";
        character57.killLine = "May you find peace in history.";
        character57.worldTitle = "Gunslingers and Gold Dust";
        character57.worldActualName = "Western2";
        character57.worldStory = "Join Dr. Henry 'Dusty Pages' Callahan in the vast, untamed frontiers of Western2. " +
        "Here, ancient secrets are buried deep beneath ghost towns and forsaken mines. " +
        "To aid Henry on his quest for the fabled Lost City of Gold, one must brave outlaws, desolate landscapes, and puzzles lost to time.";


        Character character58 = heroData.data[58];

        heroIdCount = heroIdCount + 1;
        character58.heroId = heroIdCount;
        character58.characterName = "Don Esteban 'El Zorro' Cruz";
        character58.age = 34;
        character58.era = "Golden Age of Piracy";
        character58.cost = 15000;
        character58.characterClass = CharacterClass.Warrior;
        character58.symbol = "A silver rapier crossed over a black zorro mask";
        character58.health = 120;
        character58.strength = 21; // Precision over brute force.
        character58.dexterity = 26; // Agile as a cat, with a fencer's grace.
        character58.intelligence = 22; // A keen mind for tactics and improvisation.
        character58.wisdom = 19; // Intuitive and insightful in social duels.
        character58.charisma = 24; // As charming as he is deadly.
        character58.defensePower = 18; // Quick to parry and riposte.
        character58.speed = 25; // Light on his feet, always a step ahead.
        character58.magicPower = 0; // His wit is the only magic he needs.
        character58.criticalHitChance = 30; // Strikes with lethal precision.
        character58.criticalHitDamage = 40; // His finishing moves are legendary.
        character58.accuracy = 29; // His aim never falters, be it with sword or words.
        character58.appearance = "Striking with a roguish smile, dressed in the height of swashbuckler fashion.";

        character58.backstory = "A nobleman turned rogue, Esteban wields his blade as deftly as he navigates society's web.";
        character58.personality = "Gallant, daring, with an unquenchable thirst for adventure";
        character58.hobbiesAndInterests = "Fencing, flamenco, elaborate heists";
        character58.moralAlignment = "Chaotic good";
        character58.flawsAndWeaknesses = "His pride can cloud his judgment";
        character58.strengthsAndPositiveTraits = "Unmatched swordsmanship, strategic thinker, effortlessly charismatic";
        character58.personalGoals = "To restore his family's honor and protect the downtrodden";
        character58.location = "Wherever injustice thrives, you'll find him there, rapier in hand";
        character58.introductoryDialogue = "The wind carries whispers of injustice. It leads me to you.";
        character58.attackLine = "En garde, my friend!";
        character58.equipment = "Custom-made rapier (5000 gold), ornate buckler (1500 gold), utility belt with throwing knives (2000 gold)";
        character58.specialPowers = "The Zorro’s Flurry (a blinding barrage of strikes), Shadow Step (evasion maneuver)";
        character58.requests = "Daring escapades, clues to hidden treasures, political intrigue";
        character58.favoriteEnemy = "Corrupt governors and tyrannical captains";
        character58.enemyName = "Governor Alvaro 'Iron Rule' Mendoza";
        character58.enemyDescription = "A tyrant whose greed is as vast as the seas";
        character58.killLine = "May your sins be absolved in the afterlife.";
        character58.worldTitle = "Pirates and Plunder";
        character58.worldActualName = "Pirates3";
        character58.worldStory = "Immerse in the treacherous waves of Pirates3 where Don Esteban 'El Zorro' Cruz brandishes his sword. " +
        "In this world of sea-faring thieves and gilded galleons, our hero challenges the oppressive elite. " +
        "Join him to navigate through stormy encounters, sword fights atop the crow's nest, and stealthy infiltrations into enemy forts.";



        Character character59 = heroData.data[59];


        heroIdCount = heroIdCount + 1;
        character59.heroId = heroIdCount;
        character59.characterName = "Marco 'Crimson Crest' Valenti";
        character59.age = 37;
        character59.era = "The Age of Empires";
        character59.cost = 13000;
        character59.characterClass = CharacterClass.Warrior;
        character59.symbol = "A blood-red plume atop a gilded helmet";
        character59.health = 145; // As resilient as the ancient walls of his homeland.
        character59.strength = 24; // Wields his greatsword with ease.
        character59.dexterity = 17; // Not the most agile, but can hold his own.
        character59.intelligence = 16; // Battlefield smarts honed by countless skirmishes.
        character59.wisdom = 14; // More inclined to action than contemplation.
        character59.charisma = 18; // Commands respect and loyalty.
        character59.defensePower = 25; // His armor is his bastion.
        character59.speed = 12; // His armor weighs him down, but his resolve carries him forward.
        character59.magicPower = 8; // Only a smattering of magical defenses.
        character59.criticalHitChance = 20;
        character59.criticalHitDamage = 30;
        character59.accuracy = 19; // His strikes are true and deadly.
        character59.appearance = "A towering figure, Marco's presence on the battlefield is as unmistakable as his crimson crest.";

        character59.backstory = "An exiled knight seeking to reclaim his honor and lands.";
        character59.personality = "Stern yet fair, with a fiery passion for justice.";
        character59.hobbiesAndInterests = "Forging weapons, training squires, studying historic battles.";
        character59.moralAlignment = "Lawful neutral";
        character59.flawsAndWeaknesses = "Bound by a code of honor, which can be exploited.";
        character59.strengthsAndPositiveTraits = "Unyielding courage, expert combatant, leadership qualities.";
        character59.personalGoals = "To lead his retinue to victory and restore his name.";
        character59.location = "Roaming the wilds with his loyal band, or seen sharpening his blade by the campfire.";
        character59.introductoryDialogue = "They may have taken my title, but they'll never take my spirit.";
        character59.attackLine = "For honor, for glory!";
        character59.equipment = "Greatsword (3500 gold), full plate armor (4000 gold), shield with family crest (1500 gold)";
        character59.specialPowers = "Bulwark Defense (shield wall tactic), War Cry (rallies and boosts allies)";
        character59.requests = "Quests to prove his valor, bounties for his sworn enemies.";
        character59.favoriteEnemy = "Betraying nobles and dishonest knights";
        character59.enemyName = "Sir Alaric 'The Treacherous' Roth";
        character59.enemyDescription = "A former comrade whose betrayal cost Marco everything";
        character59.killLine = "Justice, by my hand!";
        character59.worldTitle = "Battles and Brotherhood";
        character59.worldActualName = "Knights1";
        character59.worldStory = "Venture into the world of Knights1, where the echo of clashing swords rings through the valleys. " +
        "Here stands Marco 'Crimson Crest' Valenti, a knight whose honor is as unblemished as his steel. " +
        "To right the wrongs done to him, we must wade through conflicts of steel and subterfuge, facing knights and knaves alike. " +
        "Our quest? To restore a hero to his rightful place and bring about a new era of justice.";




        character.characterName = "Hakim the Healer";
        character.characterClass = CharacterClass.Healer;
        character.characterNickName = "Doc";
        character.health = 70;
        character.strength = 5;
        character.defensePower = 4;
        character.speed = 12;
        character.abilityIDs = "7"; // Heal one hero
        character.abilitiesDescription = "Doc can heal only one hero at a time.";

        character1.characterName = "Sir Cedric the Valiant";
        character1.characterClass = CharacterClass.Warrior;
        character1.characterNickName = "Valiant";
        character1.health = 100;
        character1.strength = 12;
        character1.defensePower = 10;
        character1.speed = 6;
        character1.abilityIDs = "1"; // Damage one enemy
        character1.abilitiesDescription = "Valiant can target and damage a single enemy with precision.";

        character2.characterName = "Gorath the Warbringer";
        character2.characterClass = CharacterClass.Warrior;
        character2.characterNickName = "Warbringer";
        character2.health = 105;
        character2.strength = 14;
        character2.defensePower = 12;
        character2.speed = 7;
        character2.abilityIDs = "3"; // Damage all enemies
        character2.abilitiesDescription = "Warbringer unleashes fury to damage all enemies in battle.";

        character3.characterName = "Ariella of the Crystal Spire";
        character3.characterClass = CharacterClass.Warrior;
        character3.characterNickName = "Crystal";
        character3.health = 85;
        character3.strength = 7;
        character3.defensePower = 5;
        character3.speed = 10;
        character3.abilityIDs = "15"; // Slowness Status
        character3.abilitiesDescription = "Crystal can cast a slowness curse, reducing enemy speed by 50%.";

        character4.characterName = "Zeta-5, Sentinel of the Nexus";
        character4.characterClass = CharacterClass.Warrior;
        character4.characterNickName = "Nexus";
        character4.health = 90;
        character4.strength = 13;
        character4.defensePower = 9;
        character4.speed = 7;
        character4.abilityIDs = "1"; // Damage one enemy
        character4.abilitiesDescription = "Nexus focuses to deliver powerful blows to a single enemy.";

        character5.characterName = "Marshal James 'Ironside' Corbett";
        character5.characterClass = CharacterClass.Warrior;
        character5.characterNickName = "Ironside";
        character5.health = 95;
        character5.strength = 15;
        character5.defensePower = 10;
        character5.speed = 6;
        character5.abilityIDs = "17"; // Heavy Damage
        character5.abilitiesDescription = "Ironside deals significant damage to a random enemy.";


        character6.characterName = "Eliana the Sage";
        character6.characterClass = CharacterClass.Healer;
        character6.characterNickName = "Sage";
        character6.health = 100;
        character6.strength = 6;
        character6.defensePower = 11;
        character6.speed = 5;
        character6.abilityIDs = "6"; // Heal all heroes
        character6.abilitiesDescription = "Sage provides healing to all heroes, ensuring their continued fighting capability.";

        character7.characterName = "Madeline 'Quickdraw' Boone";
        character7.characterClass = CharacterClass.Warrior;
        character7.characterNickName = "Quickdraw";
        character7.health = 105;
        character7.strength = 17;
        character7.defensePower = 12;
        character7.speed = 7;
        character7.abilityIDs = "2"; // Damage random enemy
        character7.abilitiesDescription = "Quickdraw's shots can randomly hit any enemy.";

        character8.characterName = "Victoria 'Vex' Sterling";
        character8.characterClass = CharacterClass.Mage;
        character8.characterNickName = "Vex";
        character8.health = 110;
        character8.strength = 18;
        character8.defensePower = 13;
        character8.speed = 8;
        character8.abilityIDs = "13|14"; // Confusion Status, Tiredness Status
        character8.abilitiesDescription = "Vex can cast spells to confuse or tire opponents, potentially making them attack their allies or weakening their combat abilities.";

        character9.characterName = "Tristan 'Pathfinder' Hale";
        character9.characterClass = CharacterClass.Warrior;
        character9.characterNickName = "Pathfinder";
        character9.health = 115;
        character9.strength = 19;
        character9.defensePower = 14;
        character9.speed = 9;
        character9.abilityIDs = "3"; // Damage all enemy
        character9.abilitiesDescription = "Pathfinder strikes all enemies with ranged precision.";

        character10.characterName = "Elara the Artisan";
        character10.characterClass = CharacterClass.Warrior;
        character10.characterNickName = "Artisan";
        character10.health = 120;
        character10.strength = 20;
        character10.defensePower = 15;
        character10.speed = 10;
        character10.abilityIDs = "1"; // Damage one enemy
        character10.abilitiesDescription = "Artisan focuses her skills to deliver a precise strike to a single enemy.";

        character11.characterName = "Nathaniel 'Compass' Redford";
        character11.characterClass = CharacterClass.Warrior;
        character11.characterNickName = "Compass";
        character11.health = 125;
        character11.strength = 21;
        character11.defensePower = 16;
        character11.speed = 11;
        character11.abilityIDs = "2"; // Damage random enemy
        character11.abilitiesDescription = "Compass's explorative shots randomly target enemies, exploiting their vulnerabilities.";

        character12.characterName = "Julian 'Diplomat' Maras";
        character12.characterClass = CharacterClass.Mage;
        character12.characterNickName = "Diplomat";
        character12.health = 130;
        character12.strength = 22;
        character12.defensePower = 17;
        character12.speed = 12;
        character12.abilityIDs = "13"; // Confusion Status
        character12.abilitiesDescription = "Diplomat employs his negotiating skills to confuse an enemy, causing potential friendly fire incidents.";

        character13.characterName = "Sir Gareth the Vigilant";
        character13.characterClass = CharacterClass.Warrior;
        character13.characterNickName = "Vigilant";
        character13.health = 135;
        character13.strength = 23;
        character13.defensePower = 18;
        character13.speed = 13;
        character13.abilityIDs = "1"; // Damage one enemy
        character13.abilitiesDescription = "Vigilant defends his allies with a focused attack on a single foe, showcasing his knightly prowess.";


        character14.characterName = "Bromir Stoneheart";
        character14.characterClass = CharacterClass.Warrior;
        character14.characterNickName = "Stoneheart";
        character14.health = 140;
        character14.strength = 24;
        character14.defensePower = 19;
        character14.speed = 14;
        character14.abilityIDs = "3"; // Damage all enemy
        character14.abilitiesDescription = "Stoneheart channels his inner strength to inflict damage on all enemies simultaneously.";

        character15.characterName = "Lia 'Swiftwind' Eversong";
        character15.characterClass = CharacterClass.Warrior;
        character15.characterNickName = "Swiftwind";
        character15.health = 145;
        character15.strength = 25;
        character15.defensePower = 20;
        character15.speed = 15;
        character15.abilityIDs = "2"; // Damage random enemy
        character15.abilitiesDescription = "Swiftwind's agile attacks randomly strike enemies, reflecting her swift scouting skills.";

        character16.characterName = "Sir Alden the Guardian";
        character16.characterClass = CharacterClass.Warrior;
        character16.characterNickName = "Guardian";
        character16.health = 150;
        character16.strength = 26;
        character16.defensePower = 21;
        character16.speed = 16;
        character16.abilityIDs = "1"; // Damage one enemy
        character16.abilitiesDescription = "Guardian delivers a powerful blow to a single enemy, protecting his allies through focused defense.";

        character17.characterName = "Evelyn 'Trailblazer' Hawke";
        character17.characterClass = CharacterClass.Warrior;
        character17.characterNickName = "Trailblazer";
        character17.health = 155;
        character17.strength = 27;
        character17.defensePower = 22;
        character17.speed = 17;
        character17.abilityIDs = "2"; // Damage random enemy
        character17.abilitiesDescription = "Trailblazer's pioneering spirit enables her to randomly target and disrupt enemy formations with her attacks.";

        character18.characterName = "Lia 'Nimbleleaf' Greenwillow";
        character18.characterClass = CharacterClass.Warrior;
        character18.characterNickName = "Nimbleleaf";
        character18.health = 160;
        character18.strength = 28;
        character18.defensePower = 23;
        character18.speed = 18;
        character18.abilityIDs = "2"; // Damage random enemy
        character18.abilitiesDescription = "Nimbleleaf's quick movements allow her to randomly damage enemies with unpredictable strikes.";

        character19.characterName = "Thane Kael Oathkeeper";
        character19.characterClass = CharacterClass.Warrior;
        character19.characterNickName = "Oathkeeper";
        character19.health = 165;
        character19.strength = 29;
        character19.defensePower = 24;
        character19.speed = 19;
        character19.abilityIDs = "3"; // Damage all enemy
        character19.abilitiesDescription = "Oathkeeper unleashes his arcane wrath, damaging all enemies with a burst of magical energy.";

        character20.characterName = "Marcus Valeran";
        character20.characterClass = CharacterClass.Warrior;
        character20.characterNickName = "Valeran";
        character20.health = 170;
        character20.strength = 30;
        character20.defensePower = 25;
        character20.speed = 20;
        character20.abilityIDs = "1"; // Damage one enemy
        character20.abilitiesDescription = "Valeran stands firm, delivering decisive strikes to a single adversary with knightly precision.";

        character21.characterName = "Aeliana Whisperwind";
        character21.characterClass = CharacterClass.Warrior;
        character21.characterNickName = "Whisperwind";
        character21.health = 175;
        character21.strength = 31;
        character21.defensePower = 26;
        character21.speed = 21;
        character21.abilityIDs = "2"; // Damage random enemy
        character21.abilitiesDescription = "Whisperwind's sharpshooting skills enable her to hit random targets with deadly accuracy.";

        character22.characterName = "Cassidy 'Red' Mercer";
        character22.characterClass = CharacterClass.Mage;
        character22.characterNickName = "Techno";
        character22.health = 180;
        character22.strength = 32;
        character22.defensePower = 27;
        character22.speed = 22;
        character22.abilityIDs = "13"; // Confusion Status
        character22.abilitiesDescription = "Techno uses advanced gadgets to disorient enemies, causing confusion among their ranks.";


        character23.characterName = "Nathan 'Trailseeker' Drake";
        character23.characterClass = CharacterClass.Warrior;
        character23.characterNickName = "Trailseeker";
        character23.health = 185;
        character23.strength = 33;
        character23.defensePower = 28;
        character23.speed = 23;
        character23.abilityIDs = "2"; // Damage random enemy
        character23.abilitiesDescription = "Trailseeker's explorative instincts allow him to launch unpredictable attacks on random foes.";

        character24.characterName = "Brom Ironfist";
        character24.characterClass = CharacterClass.Warrior;
        character24.characterNickName = "Ironfist";
        character24.health = 190;
        character24.strength = 34;
        character24.defensePower = 29;
        character24.speed = 24;
        character24.abilityIDs = "3"; // Damage all enemy
        character24.abilitiesDescription = "Ironfist wields his immense strength to inflict damage on all enemies, showcasing his battlefield control.";

        character25.characterName = "Seraphina Emberfell";
        character25.characterClass = CharacterClass.Warrior;
        character25.characterNickName = "Emberfell";
        character25.health = 195;
        character25.strength = 35;
        character25.defensePower = 30;
        character25.speed = 25;
        character25.abilityIDs = "17"; // Heavy Damage
        character25.abilitiesDescription = "Emberfell channels her fierce energy to deal significant damage to a random enemy.";

        character26.characterName = "Grimar Frostbeard";
        character26.characterClass = CharacterClass.Warrior;
        character26.characterNickName = "Frostbeard";
        character26.health = 200;
        character26.strength = 36;
        character26.defensePower = 31;
        character26.speed = 26;
        character26.abilityIDs = "1"; // Damage one enemy
        character26.abilitiesDescription = "Frostbeard uses his seasoned warrior skills to deliver a powerful strike to a single enemy.";

        character27.characterName = "Liam Sunward";
        character27.characterClass = CharacterClass.Warrior;
        character27.characterNickName = "Sunward";
        character27.health = 205;
        character27.strength = 37;
        character27.defensePower = 32;
        character27.speed = 27;
        character27.abilityIDs = "3"; // Damage all enemy
        character27.abilitiesDescription = "Sunward commands the battlefield with radiant fury, damaging all enemies with his strategic might.";

        character28.characterName = "Evelyn Greycastle";
        character28.characterClass = CharacterClass.Warrior;
        character28.characterNickName = "Greycastle";
        character28.health = 210;
        character28.strength = 38;
        character28.defensePower = 33;
        character28.speed = 28;
        character28.abilityIDs = "2"; // Damage random enemy
        character28.abilitiesDescription = "Greycastle's tactical acumen allows her to strike unpredictably across the battlefield, targeting foes with precision.";

        character29.characterName = "Finnian ‘Seabreaker’ Thorne";
        character29.characterClass = CharacterClass.Warrior;
        character29.characterNickName = "Seabreaker";
        character29.health = 215;
        character29.strength = 39;
        character29.defensePower = 34;
        character29.speed = 29;
        character29.abilityIDs = "3"; // Damage all enemy
        character29.abilitiesDescription = "Seabreaker's stormy wrath engulfs all enemies in battle, reflecting his mastery of naval combat.";

        character30.characterName = "Akari Windblade";
        character30.characterClass = CharacterClass.Warrior;
        character30.characterNickName = "Windblade";
        character30.health = 220;
        character30.strength = 40;
        character30.defensePower = 35;
        character30.speed = 30;
        character30.abilityIDs = "1"; // Damage one enemy
        character30.abilitiesDescription = "Windblade channels the air's might to deliver a slicing blow to a single enemy, cutting through defenses with ease.";


        character31.characterName = "Sir Tristan Veil";
        character31.characterClass = CharacterClass.Warrior;
        character31.characterNickName = "Veil";
        character31.health = 225;
        character31.strength = 41;
        character31.defensePower = 36;
        character31.speed = 31;
        character31.abilityIDs = "1"; // Damage one enemy
        character31.abilitiesDescription = "Veil focuses his martial prowess to deliver a powerful strike to a single enemy.";

        character32.characterName = "Gareth Ironclad";
        character32.characterClass = CharacterClass.Warrior;
        character32.characterNickName = "Ironclad";
        character32.health = 230;
        character32.strength = 42;
        character32.defensePower = 37;
        character32.speed = 32;
        character32.abilityIDs = "3"; // Damage all enemy
        character32.abilitiesDescription = "Ironclad wields his strength to inflict damage on all enemies, showcasing his battlefield control.";

        character33.characterName = "Bjorn Stormheart";
        character33.characterClass = CharacterClass.Warrior;
        character33.characterNickName = "Stormheart";
        character33.health = 235;
        character33.strength = 43;
        character33.defensePower = 38;
        character33.speed = 33;
        character33.abilityIDs = "17"; // Heavy Damage
        character33.abilitiesDescription = "Stormheart channels his fierce energy to deal significant damage to a random enemy.";

        character34.characterName = "Katsuro, the Jade Sentinel";
        character34.characterClass = CharacterClass.Warrior;
        character34.characterNickName = "Sentinel";
        character34.health = 240;
        character34.strength = 44;
        character34.defensePower = 39;
        character34.speed = 34;
        character34.abilityIDs = "1"; // Damage one enemy
        character34.abilitiesDescription = "Sentinel uses his disciplined technique to precisely strike a single foe.";

        character35.characterName = "Tiberius, the Iron General";
        character35.characterClass = CharacterClass.Warrior;
        character35.characterNickName = "General";
        character35.health = 245;
        character35.strength = 45;
        character35.defensePower = 40;
        character35.speed = 35;
        character35.abilityIDs = "3"; // Damage all enemy
        character35.abilitiesDescription = "General commands the battlefield, damaging all enemies with his strategic might.";

        character36.characterName = "Eirik the Frostborn";
        character36.characterClass = CharacterClass.Warrior;
        character36.characterNickName = "Frostborn";
        character36.health = 250;
        character36.strength = 46;
        character36.defensePower = 41;
        character36.speed = 36;
        character36.abilityIDs = "2"; // Damage random enemy
        character36.abilitiesDescription = "Frostborn unleashes his chilly wrath to randomly strike enemies with icy precision.";

        character37.characterName = "Isabela the Seafarer";
        character37.characterClass = CharacterClass.Warrior;
        character37.characterNickName = "Seafarer";
        character37.health = 255;
        character37.strength = 47;
        character37.defensePower = 42;
        character37.speed = 37;
        character37.abilityIDs = "3"; // Damage all enemy
        character37.abilitiesDescription = "Seafarer commands the waves to damage all enemies, showing her mastery of naval combat.";

        character38.characterName = "Captain Eduardo Blacktide";
        character38.characterClass = CharacterClass.Warrior;
        character38.characterNickName = "Blacktide";
        character38.health = 260;
        character38.strength = 48;
        character38.defensePower = 43;
        character38.speed = 38;
        character38.abilityIDs = "1"; // Damage one enemy
        character38.abilitiesDescription = "Blacktide focuses his pirate cunning to deliver a devastating blow to a single enemy.";

        character39.characterName = "Thorne 'The Fox' Redwood";
        character39.characterClass = CharacterClass.Warrior;
        character39.characterNickName = "Fox";
        character39.health = 265;
        character39.strength = 49;
        character39.defensePower = 44;
        character39.speed = 39;
        character39.abilityIDs = "2"; // Damage random enemy
        character39.abilitiesDescription = "Fox's cunning attacks allow him to strike randomly at enemies, mimicking the unpredictability of his namesake.";


        character40.characterName = "Julian 'The Strategist' Vale";
        character40.characterClass = CharacterClass.Warrior;
        character40.characterNickName = "Strategist";
        character40.health = 270;
        character40.strength = 50;
        character40.defensePower = 45;
        character40.speed = 40;
        character40.abilityIDs = "3"; // Damage all enemy
        character40.abilitiesDescription = "Strategist uses his tactical acumen to inflict damage on all enemies simultaneously, orchestrating the battlefield with precision.";

        character41.characterName = "Nathan 'The Visionary' Pierce";
        character41.characterClass = CharacterClass.Mage;
        character41.characterNickName = "Visionary";
        character41.health = 175; // Mages have lower health and defense but high utility
        character41.strength = 20;
        character41.defensePower = 20;
        character41.speed = 41;
        character41.abilityIDs = "14"; // Tiredness Status
        character41.abilitiesDescription = "Visionary casts a spell to induce tiredness in an enemy, slowing their movements and diminishing their combat effectiveness.";

        character42.characterName = "Rico 'The Pathfinder' Vega";
        character42.characterClass = CharacterClass.Warrior;
        character42.characterNickName = "Pathfinder";
        character42.health = 275;
        character42.strength = 51;
        character42.defensePower = 46;
        character42.speed = 42;
        character42.abilityIDs = "2"; // Damage random enemy
        character42.abilitiesDescription = "Pathfinder expertly navigates the battlefield to launch surprise attacks on random foes.";

        character43.characterName = "Axel 'The Sentinel' Storm";
        character43.characterClass = CharacterClass.Warrior;
        character43.characterNickName = "Sentinel";
        character43.health = 280;
        character43.strength = 52;
        character43.defensePower = 47;
        character43.speed = 43;
        character43.abilityIDs = "1"; // Damage one enemy
        character43.abilitiesDescription = "Sentinel stands his ground, delivering powerful strikes to protect his allies from harm.";

        character44.characterName = "Vigil 'The Guardian' Lightbearer";
        character44.characterClass = CharacterClass.Warrior;
        character44.characterNickName = "Guardian";
        character44.health = 285;
        character44.strength = 53;
        character44.defensePower = 48;
        character44.speed = 44;
        character44.abilityIDs = "3"; // Damage all enemy
        character44.abilitiesDescription = "Guardian commands the field with valor, dealing damage to all enemies in sight.";

        character45.characterName = "Rolan 'Swiftwind' Thorne";
        character45.characterClass = CharacterClass.Warrior;
        character45.characterNickName = "Swiftwind";
        character45.health = 290;
        character45.strength = 54;
        character45.defensePower = 49;
        character45.speed = 45;
        character45.abilityIDs = "17"; // Heavy Damage
        character45.abilitiesDescription = "Swiftwind utilizes his quick reflexes to deal a heavy blow to a random enemy, demonstrating his rapid assault skills.";

        character46.characterName = "Kael 'Ironheart' Arden";
        character46.characterClass = CharacterClass.Warrior;
        character46.characterNickName = "Ironheart";
        character46.health = 295;
        character46.strength = 55;
        character46.defensePower = 50;
        character46.speed = 46;
        character46.abilityIDs = "1"; // Damage one enemy
        character46.abilitiesDescription = "Ironheart enforces his will through a powerful strike to a single enemy, fortifying his allies' morale.";

        character47.characterName = "Bjorn 'Stormheart' Eriksson";
        character47.characterClass = CharacterClass.Warrior;
        character47.characterNickName = "Stormheart";
        character47.health = 300;
        character47.strength = 56;
        character47.defensePower = 51;
        character47.speed = 47;
        character47.abilityIDs = "3"; // Damage all enemy
        character47.abilitiesDescription = "Stormheart unleashes his tempestuous fury, striking all enemies with the force of a storm.";

        character48.characterName = "Edmund 'The Lionheart' Redmaine";
        character48.characterClass = CharacterClass.Warrior;
        character48.characterNickName = "Lionheart";
        character48.health = 305;
        character48.strength = 57;
        character48.defensePower = 52;
        character48.speed = 48;
        character48.abilityIDs = "1"; // Damage one enemy
        character48.abilitiesDescription = "Lionheart strikes with the courage of a king, delivering a powerful blow to a single enemy.";

        character49.characterName = "Edmund 'Oakheart' Bracken";
        character49.characterClass = CharacterClass.Warrior;
        character49.characterNickName = "Oakheart";
        character49.health = 310;
        character49.strength = 58;
        character49.defensePower = 53;
        character49.speed = 49;
        character49.abilityIDs = "3"; // Damage all enemy
        character49.abilitiesDescription = "Oakheart uses his enduring strength to damage all enemies, standing as steadfast as an oak.";


        character50.characterName = "Elara 'Dawnbringer' Sunshield";
        character50.characterClass = CharacterClass.Warrior;
        character50.characterNickName = "Dawnbringer";
        character50.health = 315;
        character50.strength = 59;
        character50.defensePower = 54;
        character50.speed = 50;
        character50.abilityIDs = "2"; // Damage random enemy
        character50.abilitiesDescription = "Dawnbringer's attacks illuminate the battlefield, randomly striking enemies with the light of dawn.";

        character51.characterName = "Sir Aldric 'The Stoic' Blackheart";
        character51.characterClass = CharacterClass.Warrior;
        character51.characterNickName = "Stoic";
        character51.health = 320;
        character51.strength = 60;
        character51.defensePower = 55;
        character51.speed = 51;
        character51.abilityIDs = "1"; // Damage one enemy
        character51.abilitiesDescription = "Stoic targets his foes with a calm precision, delivering devastating blows with a single strike.";

        character52.characterName = "Eldric 'Greenstride' Farrow";
        character52.characterClass = CharacterClass.Warrior;
        character52.characterNickName = "Greenstride";
        character52.health = 325;
        character52.strength = 61;
        character52.defensePower = 56;
        character52.speed = 52;
        character52.abilityIDs = "2"; // Damage random enemy
        character52.abilitiesDescription = "Greenstride moves with the swiftness of the forest winds, randomly targeting enemies with his attacks.";

        character53.characterName = "Lia 'Silverwing' Valheart";
        character53.characterClass = CharacterClass.Warrior;
        character53.characterNickName = "Silverwing";
        character53.health = 330;
        character53.strength = 62;
        character53.defensePower = 57;
        character53.speed = 53;
        character53.abilityIDs = "17"; // Heavy Damage
        character53.abilitiesDescription = "Silverwing descends upon her foes with grace, dealing heavy damage to a randomly chosen enemy.";

        character54.characterName = "Cyrus 'Shadowdancer' Zephyr";
        character54.characterClass = CharacterClass.Warrior;
        character54.characterNickName = "Shadowdancer";
        character54.health = 335;
        character54.strength = 63;
        character54.defensePower = 58;
        character54.speed = 54;
        character54.abilityIDs = "3"; // Damage all enemy
        character54.abilitiesDescription = "Shadowdancer weaves through shadows, striking all enemies with the grace of a dancer.";

        character55.characterName = "Lady Seraphina 'Ravenwood' Eldur";
        character55.characterClass = CharacterClass.Warrior;
        character55.characterNickName = "Ravenwood";
        character55.health = 340;
        character55.strength = 64;
        character55.defensePower = 59;
        character55.speed = 55;
        character55.abilityIDs = "1"; // Damage one enemy
        character55.abilitiesDescription = "Ravenwood channels her noble spirit to deliver a precise and powerful strike to a single enemy.";

        character56.characterName = "Merlin 'The Sage' Ambrosius";
        character56.characterClass = CharacterClass.Mage;
        character56.characterNickName = "Sage";
        character56.health = 180; // Mages have lower health and defense but high utility
        character56.strength = 25;
        character56.defensePower = 20;
        character56.speed = 56;
        character56.abilityIDs = "14"; // Tiredness Status
        character56.abilitiesDescription = "Sage casts ancient spells to tire enemies, reducing their combat effectiveness with his profound wisdom.";

        character57.characterName = "Dr. Henry 'Dusty Pages' Callahan";
        character57.characterClass = CharacterClass.Mage;
        character57.characterNickName = "Dusty";
        character57.health = 185;
        character57.strength = 26;
        character57.defensePower = 21;
        character57.speed = 57;
        character57.abilityIDs = "13"; // Confusion Status
        character57.abilitiesDescription = "Dusty uses his vast knowledge to confuse enemies, casting disarray among their ranks with his magical incantations.";

        character58.characterName = "Don Esteban 'El Zorro' Cruz";
        character58.characterClass = CharacterClass.Warrior;
        character58.characterNickName = "Zorro";
        character58.health = 345;
        character58.strength = 65;
        character58.defensePower = 60;
        character58.speed = 58;
        character58.abilityIDs = "2"; // Damage random enemy
        character58.abilitiesDescription = "Zorro wields his rapier with legendary finesse, unpredictably striking enemies across the battlefield.";

        character59.characterName = "Marco 'Crimson Crest' Valenti";
        character59.characterClass = CharacterClass.Warrior;
        character59.characterNickName = "Crimson";
        character59.health = 350;
        character59.strength = 66;
        character59.defensePower = 61;
        character59.speed = 59;
        character59.abilityIDs = "3"; // Damage all enemy
        character59.abilitiesDescription = "Crimson dominates the battlefield with sweeping attacks, his crimson blade striking fear and damage into all foes.";
        //Character character60 = heroData.data[60];


        //heroIdCount = heroIdCount + 1;
        //character60.characterName = "Edmund 'The Lionheart' Redmaine";
        //character60.age = 52;
        //character60.era = "The Golden Age";
        //character60.cost = 25000;
        //character60.characterClass = CharacterClass.Warrior;
        //character60.symbol = "A regal lion crowned in gold";
        //character60.health = 170; // A seasoned warrior king, robust and battle-hardened.
        //character60.strength = 22; // His might is as much political as it is physical.
        //character60.dexterity = 15; // Dignified with his movements, each step calculated.
        //character60.intelligence = 25; // A brilliant strategist and a wise ruler.
        //character60.wisdom = 27; // Decades of rule have sharpened his insights.
        //character60.charisma = 30; // His presence commands awe and inspires loyalty.
        //character60.defensePower = 20; // The king's guard is never far, his armor forged by master smiths.
        //character60.speed = 10; // Not the swiftest, his gait is steady and sure.
        //character60.magicPower = 18; // Versed in the arcane arts, a protector of ancient secrets.
        //character60.criticalHitChance = 15;
        //character60.criticalHitDamage = 25;
        //character60.accuracy = 20; // A lifetime of training makes his aim true.
        //character60.appearance = "Edmund stands tall, his majestic beard a symbol of his storied reign.";

        //character60.backstory = "Ascending to the throne at a young age, Edmund solidified his rule with benevolence and might.";
        //character60.personality = "Just and noble, but not without a temper when roused.";
        //character60.hobbiesAndInterests = "Royal hunts, overseeing tourneys, patron of the arts.";
        //character60.moralAlignment = "Lawful good";
        //character60.flawsAndWeaknesses = "His trust in his advisors is sometimes misplaced, his sense of duty can blind him.";
        //character60.strengthsAndPositiveTraits = "Unmatched leadership, a unifying figure, a strategic mind.";
        //character60.personalGoals = "To leave a legacy that will endure the ages, ensure the prosperity of his kingdom.";
        //character60.location = "In the grand halls of his ancestors or on the battlefield leading his knights.";
        //character60.introductoryDialogue = "A king is only as noble as the causes he serves.";
        //character60.attackLine = "For the glory of the realm!";
        //character60.equipment = "Royal greatsword (5000 gold), ceremonial armor (7000 gold), king's scepter (3000 gold)";
        //character60.specialPowers = "Royal Decree (boosts ally morale), King's Shield (protective barrier), Ancestral Wisdom (enhances strategic decisions)";
        //character60.requests = "Allegiances for his cause, rare artifacts for the crown's collection.";
        //character60.favoriteEnemy = "Usurpers to the throne and invaders";
        //character60.enemyName = "Morgath 'The Usurper' Blackhand";
        //character60.enemyDescription = "A formidable rival who seeks to claim the throne through blood and shadow";
        //character60.killLine = "For every son and daughter of this kingdom!";
        //character60.worldTitle = "The Reign of Majesty";
        //character60.worldActualName = "Empire";
        //character60.worldStory = "In the world of Empire, the towering spires and grand castles speak of age-old legacies. " +
        //"Here, Edmund 'The Lionheart' Redmaine, a king as wise as the ancients, navigates the intricate tapestry of royal duty and destiny. " +
        //"Embarking on a quest within these lands, we encounter loyal vassals and treacherous plots, all under the watchful gaze of the king. " +
        //"The crown's weight is heavy, the throne's reach far; join in the king’s noble quest for peace and prosperity.";






        //Character character62 = heroData.data[62];


        //heroIdCount = heroIdCount + 1;
        //character62.characterName = "Elara 'Dawnbringer' Sunshield";
        //character62.age = 27;
        //character62.era = "Era of Enlightenment";
        //character62.cost = 15000;
        //character62.characterClass = CharacterClass.Paladin;
        //character62.symbol = "A radiant sunburst with a sword";
        //character62.health = 135; // A resilient warrior of light.
        //character62.strength = 23; // Formidable in battle.
        //character62.dexterity = 16; // Solid, but prefers power over speed.
        //character62.intelligence = 19; // Wise in the ways of her order.
        //character62.wisdom = 21; // Enlightened by her faith.
        //character62.charisma = 24; // Inspires those around her.
        //character62.defensePower = 20; // Cloaked in holy armor.
        //character62.speed = 15; // Deliberate and purposeful.
        //character62.magicPower = 18; // Wields divine magic.
        //character62.criticalHitChance = 15;
        //character62.criticalHitDamage = 30;
        //character62.accuracy = 22; // Strikes with divine precision.
        //character62.appearance = "Elara's presence is commanding, with a gaze as piercing as the dawn.";

        //character62.backstory = "Born into nobility, Elara chose the path of the divine warrior to lead her people.";
        //character62.personality = "Benevolent and just, with an unshakeable moral compass.";
        //character62.hobbiesAndInterests = "Studying ancient texts, engaging in diplomatic missions.";
        //character62.moralAlignment = "Lawful good";
        //character62.flawsAndWeaknesses = "Bears the weight of leadership, sometimes to a fault.";
        //character62.strengthsAndPositiveTraits = "Charismatic leader, skilled in combat and diplomacy, a beacon of hope.";
        //character62.personalGoals = "To unite the fractured kingdoms under a banner of peace and prosperity.";
        //character62.location = "The grand halls of the Sunshield Keep or on the frontlines of battle.";
        //character62.introductoryDialogue = "The light shall guide us through darkest times. Will you follow?";
        //character62.attackLine = "By the dawn, be vanquished!";
        //character62.equipment = "Sunforged longsword (5000 gold), crest shield (3000 gold), sanctified armor (5000 gold)";
        //character62.specialPowers = "Radiant Strike (blinding light and damage), Shield of Faith (protective barrier), Healing Aura (restores health to allies)";
        //character62.requests = "Relics of the Light, sacred tomes.";
        //character62.favoriteEnemy = "Forces of darkness, those who sow chaos and despair.";
        //character62.enemyName = "Maldrax 'The Shadowveil'";
        //character62.enemyDescription = "A warlock draped in darkness, seeking to extinguish the light.";
        //character62.killLine = "May the light reclaim you.";
        //character62.worldTitle = "The Crusade of the Sunshield";
        //character62.worldActualName = "Knights1";
        //character62.worldStory = "Elara 'Dawnbringer' Sunshield stands as the bastion of hope. " +
        //"Against a backdrop of strife, her quest for unity is the kingdom's last stand against division. " +
        //"Join her crusade, restore the fractured lands, and become part of a legend that will shine for the ages.";

    }
    private void EnhancerItems()
    {
        //foreach (StatEnhancerItem s in heroData.itemsData)
        //{
        //    s.isTaken = false;
        //}
        //foreach (Character c in heroData.data)
        //{
        //    List<StatEnhancerItem> filter_1 = heroData.itemsData.Where(s => s.itemClass == System.Enum.Parse<StatEnhancerItem.ItemClass>(c.characterClass.ToString())).ToList();
        //    List<StatEnhancerItem> filter_2 = filter_1.Where(s => s.isTaken == false).ToList();

        //    if (filter_2.Count >= 5)
        //    {
        //        c.enchancerItems = filter_2.OrderBy(arg => Guid.NewGuid()).Take(5).ToList();
        //        foreach (StatEnhancerItem s in c.enchancerItems)
        //        {
        //            s.isTaken = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (StatEnhancerItem s in filter_1)
        //        {
        //            s.isTaken = false;
        //            c.enchancerItems = filter_1.OrderBy(arg => Guid.NewGuid()).Take(5).ToList();
        //        }
        //    }

        //    //c.enchancerItems = heroData.itemsData.Where(s => s.itemClass == System.Enum.Parse<StatEnhancerItem.ItemClass>(c.characterClass.ToString())).OrderBy(arg => Guid.NewGuid()).Take(5).ToList();
        //}
    }

    [SerializeField] private List<World_Data> worldsWithFiveBattles = new List<World_Data>();
    [SerializeField] private List<World_Data> worldsWithFourBattles = new List<World_Data>();

    private void SetData()
    {
        foreach (var data in heroData.data)
        {
            if (data.world.Battles.Count == 5)
            {
                data.world.Battles = worldsWithFiveBattles[0].Battles;
                worldsWithFiveBattles.Remove(worldsWithFiveBattles[0]);
            }
            else if (data.world.Battles.Count == 4)
            {
                data.world.Battles = worldsWithFourBattles[0].Battles;
                worldsWithFourBattles.Remove(worldsWithFourBattles[0]);
            }
        }
    }
}
