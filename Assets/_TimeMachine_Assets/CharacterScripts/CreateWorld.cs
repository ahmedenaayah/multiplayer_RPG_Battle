 
using UnityEngine;
using UnityEditor;
 
using Ares.Examples;

public class CreateWorld : MonoBehaviour
{
    [SerializeField]
    private World world;

    [SerializeField]
    private HeroesData heroesData;

    [SerializeField] private VillainsData villainsData;

    private void Start()
    {
        //FillWorldInfo();
        //AllItems();
       SetLevelIds();
      // SetBossIds();

#if UNITY_EDITOR
           EditorUtility.SetDirty(world);
#endif
    }
    private void FillWorldInfo()
    {
        World_Data world_0 = world.worlds[0];

        world_0.level = 1;
        world_0.windowImage = heroesData.data[0].icon;
        world_0.HeroToUnlock = heroesData.data[0].charaterPrefab;
        world_0.Background = heroesData.data[0].world.worldBackgroundImage;
        world_0.worldTitle = "Mystical Jungle";
        world_0.worldActualName = "Adventure 1";
        world_0.WorldUse = 1;
        world_0.worldDescription = "A dense and mysterious jungle filled with ancient ruins, hidden treasures, and dangerous creatures";
        world_0.worldStory = "The Mystical Jungle is a place of untold secrets and forgotten treasures. The player takes on the role of an adventurer, venturing into the jungle in search of a legendary artifact said to grant immense power to whoever possesses it. To reach the artifact, the player must navigate through treacherous terrain, survive against deadly creatures, and solve ancient puzzles to uncover the secrets of the jungle. Along the way, the player will encounter other adventurers, some friendly and some hostile, and must make decisions that will affect the outcome of the quest.";


        World_Data world_1 = world.worlds[1];

        world_1.level = 2;
        world_1.windowImage = heroesData.data[1].icon;
        world_1.HeroToUnlock = heroesData.data[1].charaterPrefab;
        world_1.Background = heroesData.data[1].world.worldBackgroundImage;
        world_1.worldTitle = "The Forest of Serenity";
        world_1.worldActualName = "Adventure 1";
        world_1.WorldUse = 2;
        world_1.worldDescription = "A range of peaks shrouded in mist and mystery, home to ancient ruins, hidden caves, and treacherous passes.";
        world_1.worldStory = "Long ago, this forest were home to a powerful and ancient civilization, but their hubris led to a terrible curse and the destruction of their cities. Now, it is a place of danger and mystery, where brave adventurers explore in search of treasure and magic.";



        World_Data world_2 = world.worlds[2];

        world_2.level = 3;
        world_2.windowImage = heroesData.data[2].icon;
        world_2.HeroToUnlock = heroesData.data[2].charaterPrefab;
        world_2.Background = heroesData.data[2].world.worldBackgroundImage;
        world_2.worldTitle = "The Abandoned Island";
        world_2.worldActualName = "BattleRoyale 1";
        world_2.WorldUse = 1;
        world_2.worldDescription = "A deserted island where a Battle Royale tournament takes place. The island is filled with dangerous terrain and hidden weapons, forcing players to fight for survival and ultimately be the last one standing";
        world_2.worldStory = "The Abandoned Island was once a thriving vacation spot, but was eventually abandoned due to mysterious and unexplained events. The island was then taken over by a group of wealthy individuals who use it as the location for their annual Battle Royale tournament. Contestants are dropped onto the island with nothing but the clothes on their backs and must fight to survive using any means necessary. The tournament is highly secretive and only the elite are invited to participate, with the winner receiving a large cash prize";


        World_Data world_3 = world.worlds[3];

        world_3.level = 4;
        world_3.windowImage = heroesData.data[3].icon;
        world_3.HeroToUnlock = heroesData.data[3].charaterPrefab;
        world_3.Background = heroesData.data[3].world.worldBackgroundImage;
        world_3.worldTitle = "The Royale Island";
        world_3.worldActualName = "BattleRoyale 1";
        world_3.WorldUse = 2;
        world_3.worldDescription = "A remote island where players are dropped off to fight to the death until only one remains";
        world_3.worldStory = "The Battle Royale Island is a place where players from all over the world are dropped off to fight for survival. The island is filled with weapons and resources, but players must also contend with unpredictable weather and dangerous wildlife. The ultimate goal is to be the last person standing and be declared the winner of the Battle Royale. Players must use strategy, skill, and luck to outwit and outlast their opponents in order to come out on top";


        World_Data world_4 = world.worlds[4];

        world_4.level = 5;
        world_4.windowImage = heroesData.data[4].icon;
        world_4.HeroToUnlock = heroesData.data[4].charaterPrefab;
        world_4.Background = heroesData.data[4].world.worldBackgroundImage;
        world_4.worldTitle = "The Town of Millville";
        world_4.worldActualName = "City 1";
        world_4.WorldUse = 1;
        world_4.worldDescription = "A small town plagued by gang warfare and one scientist who tries to find ways to help the community";
        world_4.worldStory = "The small town of Millville had always been a peaceful place, but in recent years, it had been plagued by gang warfare. One scientist, who lived on the outskirts of town, had a good heart and often tried to find ways to help the community. One day, the scientist was working on a new invention in his lab when he heard a commotion outside. He looked out the window and saw a group of gang members surrounding his house. They were led by the ruthless gang leader, who had a reputation for being violent and unpredictable. The scientist knew he was trapped and had no way to escape. He considered using his invention as a weapon to defend himself, but he hesitated, not wanting to cause harm to anyone. The scientist fought back as best he could, but he was no match for the gang members. As he lay on the ground, badly injured, he thought about all the good he had tried to do in the world and hoped that his efforts had not been in vain";


        



        World_Data world_5 = world.worlds[5];

        world_5.level = 6;
        world_5.windowImage = heroesData.data[5].icon;
        world_5.HeroToUnlock = heroesData.data[5].charaterPrefab;
        world_5.Background = heroesData.data[5].world.worldBackgroundImage;
        world_5.worldTitle = "New City";
        world_5.worldActualName = "City 1";
        world_5.WorldUse = 2;
        world_5.worldDescription = "A bustling metropolis of towering skyscrapers, crowded streets, and endless lights but beneath the shiny surface lies a seedy underbelly of crime and corruption controlled by powerful gangs and ruthless mob bosses.";
        world_5.worldStory = "New City was once a shining beacon of progress and prosperity. But as the years passed, the city's rapid growth attracted the attention of powerful criminal organizations, who saw an opportunity to control the city's wealth and resources. The gangs quickly took control of the city's criminal underworld, using their power and influence to corrupt the city's politicians, businessmen, and law enforcement. As the city spiraled into chaos, the detective emerged as a hero, using his skills and his determination to fight back against the gangs and restore order to the city. But as the war between the detective and the gangs rages on, the fate of New City hangs in the balance.";



        World_Data world_6 = world.worlds[6];

        world_6.level = 7;
        world_6.windowImage = heroesData.data[6].icon;
        world_6.HeroToUnlock = heroesData.data[6].charaterPrefab;
        world_6.Background = heroesData.data[6].world.worldBackgroundImage;
        world_6.worldTitle = "The Underground Kingdom";
        world_6.worldActualName = "Dungeon 1";
        world_6.WorldUse = 1;
        world_6.worldDescription = "A dark, twisted land deep beneath the earth's surface, once a peaceful kingdom, now overrun by the evil Zelda and his army of skeletons";
        world_6.worldStory = "The underground kingdom was once a peaceful and prosperous land, filled with good people with their good hearts and helping nature. It was protected by a great warrior who looked like he was born for that duty. Under his protection, there was no room for injustice and crimes. Everything was going fine until one day, an army of Zelda appeared out of nowhere and invaded the kingdom. They killed and tortured many innocent people. The warrior stood before them like a barrier that could not be broken. But it was only a matter of time before Zelda and his army conquered the place, defeated the warrior and captured him. The warrior was taken to prison and tortured to death, but he never gave up and was waiting for the time he would get out and save his people from that evil Zelda.";

        World_Data world_7 = world.worlds[7];

        world_7.level = 8;
        world_7.windowImage = heroesData.data[7].icon;
        world_7.HeroToUnlock = heroesData.data[7].charaterPrefab;
        world_7.Background = heroesData.data[7].world.worldBackgroundImage;
        world_7.worldTitle = "The Dungeon";
        world_7.worldActualName = "Dungeon 1";
        world_7.WorldUse = 2;
        world_7.worldDescription = "A labyrinth of dark corridors and twisted passageways, filled with danger and untold treasures";
        world_7.worldStory = "The dungeon is an ancient place that lay deep beneath the earth. It was a place of great danger and untold treasures, a true test for any adventurer brave enough to enter. The walls were made of ancient stone, worn smooth by the passage of time. The air was damp and musty, and the only light came from flickering torches that illuminated the way. The dungeon was said to be home to many terrifying creatures, from giant spiders and giant rats to giant beasts that roamed the deep";
        

        World_Data world_8 = world.worlds[8];

        world_8.level = 9;
        world_8.windowImage = heroesData.data[8].icon;
        world_8.HeroToUnlock = heroesData.data[8].charaterPrefab;
        world_8.Background = heroesData.data[8].world.worldBackgroundImage;
        world_8.worldTitle = "The Medieval Kingdom";
        world_8.worldActualName = "Knights 1";
        world_8.WorldUse = 1;
        world_8.worldDescription = "A kingdom in the medieval time where a great soldier is bound by his loyalty and duty to the throne and his people";
        world_8.worldStory = "In a medieval kingdom, there lived a great soldier who was bound to the throne by his loyalty and duty. He had fought in many wars, always putting the welfare of his people first. His bravery and selflessness were known throughout the land, and he was greatly admired by all. Despite the numerous battles he had fought, the soldier never wavered in his dedication to his kingdom and its people. He worked tirelessly to ensure their safety and prosperity, always putting their needs before his own. As time passed, the soldier's reputation for honor and valor only grew, and he became a symbol of hope and strength for all those who looked up to him. And although he faced many challenges and dangers along the way, he remained unwavering in his commitment to serve his kingdom and its people with distinction.";


        World_Data world_9 = world.worlds[9];

        world_9.level = 10;
        world_9.windowImage = heroesData.data[9].icon;
        world_9.HeroToUnlock = heroesData.data[9].charaterPrefab;
        world_9.Background = heroesData.data[9].world.worldBackgroundImage;
        world_9.worldTitle = "The Realm of Knights";
        world_9.worldActualName = "Knights 1";
        world_9.WorldUse = 2;
        world_9.worldDescription = "A land of chivalry and honor, where brave knights defend the kingdom from enemies and monsters. The kingdom is ruled by a fair and just king, and the knights are the protectors of the people";
        world_9.worldStory = "The Realm of Knights has been at peace for many years, but now an ancient evil has risen from the depths of the earth. The kingdom is under attack from an army of monsters, led by a powerful sorcerer. The knights must gather their strength and defend the kingdom from this new threat, before it is too late";


        World_Data world_10 = world.worlds[10];

        world_10.level = 11;
        world_10.windowImage = heroesData.data[10].icon;
        world_10.HeroToUnlock = heroesData.data[10].charaterPrefab;
        world_10.Background = heroesData.data[10].world.worldBackgroundImage;
        world_10.worldTitle = "Ancient Pirate World";
        world_10.worldActualName = "Pirates 1";
        world_10.WorldUse = 1;
        world_10.worldDescription = "A place where ancient pirates roamed the seas, searching for treasure and adventure";
        world_10.worldStory = "In the ancient world, piracy was a way of life for many. The seas were filled with ruthless pirates, who would stop at nothing to claim their riches. The player takes on the role of a young pirate, just starting out in the world of piracy and must navigate treacherous waters, battle other pirate ships and outsmart rival crews in order to become the most feared and respected pirate of the ancient world. Along the way, the player will encounter mythical creatures, uncover hidden treasures and make alliances with other pirates in order to become the ultimate ruler of the ancient pirate world";


        World_Data world_11 = world.worlds[11];

        world_11.level = 12;
        world_11.windowImage = heroesData.data[11].icon;
        world_11.HeroToUnlock = heroesData.data[11].charaterPrefab;
        world_11.Background = heroesData.data[11].world.worldBackgroundImage;
        world_11.worldTitle = "Caribbean Sea";;
        world_11.worldActualName = "Pirates 1";
        world_11.WorldUse = 2;
        world_11.worldDescription = "A dangerous place filled with ruthless pirates, treasure and adventure";
        world_11.worldStory = "In the 18th century, the Caribbean Sea was a hotbed of piracy. Among the most notorious of these pirates was Captain Blackbeard and his crew. The player takes on the role of a young pirate, just starting out in the world of piracy and must navigate treacherous waters, battle other pirate ships and outsmart rival crews in order to become the most feared and respected pirate on the seas and ultimately defeat Captain Blackbeard to become Pirate King";


        World_Data world_12 = world.worlds[12];

        world_12.level = 13;
        world_12.windowImage = heroesData.data[12].icon;
        world_12.HeroToUnlock = heroesData.data[12].charaterPrefab;
        world_12.Background = heroesData.data[12].world.worldBackgroundImage;
        world_12.worldTitle = "Feudal Japan";
        world_12.worldActualName = "Samurai 1";
        world_12.WorldUse = 1;
        world_12.worldDescription = "A land of tradition and intense warrior battles";
        world_12.worldStory = "In feudal Japan, the samurai were the elite warriors of the society, serving the daimyos and shogun. The player takes on the role of a young samurai, who must train and master the art of the sword in order to gain the respect of their peers and eventually become the top samurai in the land. Along the way, they must face off against rival samurai, navigate the politics of the time, and ultimately defeat the warlord who threatens the stability of the land.";


        World_Data world_13 = world.worlds[13];

        world_13.level = 14;
        world_13.windowImage = heroesData.data[13].icon;
        world_13.HeroToUnlock = heroesData.data[13].charaterPrefab;
        world_13.Background = heroesData.data[13].world.worldBackgroundImage;
        world_13.worldTitle = "Land of Honour";
        world_13.worldActualName = "Samurai 1";
        world_13.WorldUse = 2;
        world_13.worldDescription = "A land of honor, duty and the way of the sword";
        world_13.worldStory = "In the late 16th century, Feudal Japan was a land of warring states, ruled by powerful lords known as Daimyos. The player takes on the role of a young samurai, who is a member of a powerful clan, and must navigate the politics and conflicts of the time. The player must prove themselves in battle, gain the respect of their clan and ultimately defeat the rival Daimyo to become the ruler of the land and bring peace to Feudal Japan";


        World_Data world_14 = world.worlds[14];

        world_14.level = 15;
        world_14.windowImage = heroesData.data[14].icon;
        world_14.HeroToUnlock = heroesData.data[14].charaterPrefab;
        world_14.Background = heroesData.data[14].world.worldBackgroundImage;
        world_14.worldTitle = "Neo-Tokyo";
        world_14.worldActualName = "SciFiCity 1";
        world_14.WorldUse = 1;
        world_14.worldDescription = "A bustling metropolis in a dystopian future, where advanced technology and cyberpunk elements coexist with crime and corruption";
        world_14.worldStory = "In the year 2077, a catastrophic event known as the 'Great Dislocation' has left much of the world in ruins. Among the few cities that have managed to rebuild and thrive is Neo-Tokyo, a sprawling metropolis that is both a symbol of hope and a breeding ground for crime and corruption. The player takes on the role of a member of a special police force known as the Cyber Crime Unit, tasked with taking down the city's most dangerous criminals and keeping its citizens safe";


        World_Data world_15 = world.worlds[15];

        world_15.level = 16;
        world_15.windowImage = heroesData.data[15].icon;
        world_15.HeroToUnlock = heroesData.data[15].charaterPrefab;
        world_15.Background = heroesData.data[15].world.worldBackgroundImage;
        world_15.worldTitle = "Neon City";
        world_15.worldActualName = "ScifiCity 1";
        world_15.WorldUse = 2;
        world_15.worldDescription = "A futuristic metropolis where technology and humanity coexist in a delicate balance";
        world_15.worldStory = "In the year 2050, humanity has developed advanced technology that has drastically changed the way we live. Neon City is the shining example of this progress, a sprawling metropolis where towering skyscrapers and neon lights illuminate the streets. However, not all is well in Neon City. A powerful corporation known as the Syndicate has taken control, using their advanced technology to oppress and control the citizens. The player takes on the role of a hacker, fighting against the Syndicate and their corrupt ways in order to bring freedom and justice to Neon City";        


        World_Data world_16 = world.worlds[16];

        world_16.level = 17;
        world_16.windowImage = heroesData.data[16].icon;
        world_16.HeroToUnlock = heroesData.data[16].charaterPrefab;
        world_16.Background = heroesData.data[16].world.worldBackgroundImage;
        world_16.worldTitle = "Viking's Kingdom";
        world_16.worldActualName = "Vikings 1";
        world_16.WorldUse = 1;
        world_16.worldDescription = "A land of fierce warriors and ancient magic, once a prosperous kingdom, now overrun by demons and haunted by ghosts";
        world_16.worldStory = "It was the year 793 CE, when one of the greatest warriors the earth has ever seen was born. This is the period of the Vikings. The Viking along with his people used to trek and conquer the places he visited. With time he decided to settle at one place and take care of his people. The Viking and his people believed in a witch who used to pray for the welfare of the place and used to protect the place from evil powers. The witch chant the mantras to keep the place sealed one day when the witch tried to chant a new mantra something unexpected happened. The underworld (place where demons stay) was disturbed. The earth shook and some demons came to the earth's surface. The Guardians took the forest and let no humans enter into it. The ones tried were never out of it. The Ghosts that were controlled by Yeti were in the village in no time and started to haunt people and the Yeti started to kill people for fun.The Viking thought to kill these demons but keeping the safety of his people in mind he escaped from there to a nearby island and started living there.But the witch stayed back and sealed the demons in the place.Whenever someone gets near to to the area they were brutally murdered by these demons. And the long wait of the viking to get back to his place still continues.";


        World_Data world_17 = world.worlds[17];
    world_17.level = 18;
        world_17.windowImage = heroesData.data[17].icon;
        world_17.HeroToUnlock = heroesData.data[17].charaterPrefab;
        world_17.Background = heroesData.data[17].world.worldBackgroundImage;
        world_17.worldTitle = "Viking Land";
        world_17.worldActualName = "Vikings 1";
        world_17.WorldUse = 2;
        world_17.worldDescription = "A rugged, wild land of fierce warriors and epic battles";
        world_17.worldStory = "In the land of the Vikings, strength and bravery are everything. The player takes on the role of a young Viking warrior, who must prove themselves in battle and earn the respect of their clan. They must navigate the harsh terrain, battle rival clans and monsters, and ultimately become the leader of their own Viking clan and conquer new lands";



        World_Data world_18 = world.worlds[18];
    world_18.level = 19;
        world_18.windowImage = heroesData.data[18].icon;
        world_18.HeroToUnlock = heroesData.data[18].charaterPrefab;
        world_18.Background = heroesData.data[18].world.worldBackgroundImage;
        world_18.worldTitle = "The Level 19";
        world_18.worldActualName = "Western 1";
        world_18.WorldUse = 1;
        world_18.worldDescription = "";
        world_18.worldStory = "";



        World_Data world_19 = world.worlds[19];

        world_19.level = 20;
        world_19.windowImage = heroesData.data[19].icon;
        world_19.HeroToUnlock = heroesData.data[19].charaterPrefab;
        world_19.Background = heroesData.data[19].world.worldBackgroundImage;
        world_19.worldTitle = "The Level 20";
        world_19.worldActualName = "Western 1";
        world_19.WorldUse = 2;
        world_19.worldDescription = "";
        world_19.worldStory = "";


        World_Data world_20 = world.worlds[20];

        world_20.level = 21;
        world_20.windowImage = heroesData.data[20].icon;
        world_20.HeroToUnlock = heroesData.data[20].charaterPrefab;
        world_20.Background = heroesData.data[20].world.worldBackgroundImage;
        world_20.worldTitle = "The Nature";
        world_20.worldActualName = "Nature";
        world_20.WorldUse = 1;
        world_20.worldDescription = "A mystical and magical forest, filled with ancient trees and powerful spirits, revered by the local villagers as a place of healing and spiritual guidance";
        world_20.worldStory = "For centuries, the Forest has been a place of pilgrimage for those in need of spiritual guidance and healing. The forest is home to powerful spirits, who are said to have the ability to cure any illness and grant blessings to those who seek their help. The player takes on the role of a young priest, who must journey into the forest and prove themselves worthy of the spirits' favor by completing a series of challenges and trials. Along the way, the player will encounter treacherous creatures, make allies with other spiritual seekers and master the art of healing in order to earn the blessings of the spirits and become the most revered and powerful priest in the land";


        World_Data world_21 = world.worlds[21];

        world_21.level = 22;
        world_21.windowImage = heroesData.data[21].icon;
        world_21.HeroToUnlock = heroesData.data[21].charaterPrefab;
        world_21.Background = heroesData.data[21].world.worldBackgroundImage;
        world_21.worldTitle = "The Level 22";
        world_21.worldActualName = "Nature";
        world_21.WorldUse = 2;
        world_21.worldDescription = "";
        world_21.worldStory = "";


        World_Data world_22 = world.worlds[22];

        world_22.level = 23;
        world_22.windowImage = heroesData.data[22].icon;
        world_22.HeroToUnlock = heroesData.data[22].charaterPrefab;
        world_22.Background = heroesData.data[22].world.worldBackgroundImage;
        world_22.worldTitle = "The Lost City";
        world_22.worldActualName = "Adventure 2";
        world_22.WorldUse = 1;
        world_22.worldDescription = "A mysterious and ancient city hidden deep in the jungle, filled with hidden treasures and deadly traps";
        world_22.worldStory = "For centuries, stories have been told of a lost city hidden deep in the jungle, said to be filled with untold riches and ancient artifacts. Many have searched for it, but none have returned. The player takes on the role of an adventurer, determined to uncover the secrets of the lost city. They must navigate through treacherous jungle terrain, avoid deadly traps and fight off dangerous creatures in order to uncover the truth and claim the treasures hidden within.";




        World_Data world_23 = world.worlds[23];

        world_23.level = 24;
        world_23.windowImage = heroesData.data[23].icon;
        world_23.HeroToUnlock = heroesData.data[23].charaterPrefab;
        world_23.Background = heroesData.data[23].world.worldBackgroundImage;
        world_23.worldTitle = "The Wild Frontier";
        world_23.worldActualName = "Adventure 2";
        world_23.WorldUse = 2;
        world_23.worldDescription = "The Wild Frontier is a vast and untamed land, filled with towering mountains, dense forests, and treacherous rivers. It is a place of beauty and danger, where brave explorers and ruthless bandits alike come to test their mettle. ";
        world_23.worldStory = "The Wild Frontier has always been a land of opportunity and adventure. For centuries, brave explorers have ventured into its rugged terrain in search of treasure and fame. But as the population of the nearby kingdoms grew, so too did the demand for resources. Timber and minerals were needed to fuel the expansion, and soon the Wild Frontier was being exploited by ruthless corporations and their armies of workers. But the land and its inhabitants would not be tamed so easily. The native tribes fought back against the invaders, using their knowledge of the land to launch devastating guerilla attacks. Bandits and outlaws flocked to the Frontier, using its vastness as a hideout from the law. As the years went by, the Frontier became a dangerous and lawless place, where only the strong and cunning could survive. But for those with the courage and determination to brave its dangers, the Wild Frontier still holds untold riches and untold adventure";

        World_Data world_24 = world.worlds[24];

        world_24.level = 25;
        world_24.windowImage = heroesData.data[24].icon;
        world_24.HeroToUnlock = heroesData.data[24].charaterPrefab;
        world_24.Background = heroesData.data[24].world.worldBackgroundImage;
        world_24.worldTitle = "The Battle Royale";
        world_24.worldActualName = "BattleRoyale 2";
        world_24.WorldUse = 1;
        world_24.worldDescription = "A remote island where various contestants are stranded and forced to fight until only one is left standing. The island is filled with deadly traps and weapons, adding to the danger and excitement of the competition";
        world_24.worldStory = "The Battle Royale Island was created as a form of entertainment for the wealthy elite. They would watch as contestants were dropped onto the island and forced to fight until only one was left alive. The contestants were chosen from various backgrounds, including criminals, soldiers, and even civilians. As the years passed, the Battle Royale Island became a sensation, drawing in millions of viewers from around the world. But as the stakes got higher, the dangers on the island became more severe and the competition more ruthless. Now, contestants must not only fight for survival, but also for the chance at fame and fortune";

        World_Data world_25 = world.worlds[25];

        world_25.level = 26;
        world_25.windowImage = heroesData.data[25].icon;
        world_25.HeroToUnlock = heroesData.data[25].charaterPrefab;
        world_25.Background = heroesData.data[25].world.worldBackgroundImage;
        world_25.worldTitle = "The Level 26";
        world_25.worldActualName = "BattleRoyale 2";
        world_25.WorldUse = 2;
        world_25.worldDescription = "";
        world_25.worldStory = "";

        //Duplicated Scenes

        World_Data world_26 = world.worlds[26];

        world_26.level = 27;
        world_26.windowImage = heroesData.data[26].icon;
        world_26.HeroToUnlock = heroesData.data[26].charaterPrefab;
        world_26.Background = heroesData.data[26].world.worldBackgroundImage;
        world_26.worldTitle = "The Level 27";
        world_26.worldActualName = "City 2";
        world_26.WorldUse = 1;
        world_26.worldDescription = "";
        world_26.worldStory = "";


        World_Data world_27 = world.worlds[27];

        world_27.level = 28;
        world_27.windowImage = heroesData.data[27].icon;
        world_27.HeroToUnlock = heroesData.data[27].charaterPrefab;
        world_27.Background = heroesData.data[27].world.worldBackgroundImage;
        world_27.worldTitle = "The Level 28";
        world_27.worldActualName = "City 2";
        world_27.WorldUse = 2;
        world_27.worldDescription = "";
        world_27.worldStory = "";

        World_Data world_28 = world.worlds[28];

        world_28.level = 29;
        world_28.windowImage = heroesData.data[28].icon;
        world_28.HeroToUnlock = heroesData.data[28].charaterPrefab;
        world_28.Background = heroesData.data[28].world.worldBackgroundImage;
        world_28.worldTitle = "Eldrida Ruins";
        world_28.worldActualName = "Dungeon 2";
        world_28.WorldUse = 1;
        world_28.worldDescription = "The ancient ruins of a lost city filled with untold riches and powerful artifacts, but also cursed and filled with traps, puzzles and deadly monsters";
        world_28.worldStory = "The ruins of Eldrida were built by a powerful civilization that predates recorded history. The city is said to be filled with untold riches and powerful artifacts, but it is also said to be cursed. Many who have ventured into the city have never returned. The player must explore the ruins, uncover its secrets, and survive the dangers that lurk within.";

        World_Data world_29 = world.worlds[29];

        world_29.level = 30;
        world_29.windowImage = heroesData.data[29].icon;
        world_29.HeroToUnlock = heroesData.data[29].charaterPrefab;
        world_29.Background = heroesData.data[29].world.worldBackgroundImage;
        world_29.worldTitle = "The Home Of Darkness";
        world_29.worldActualName = "Dungeon 2";
        world_29.WorldUse = 2;
        world_29.worldDescription = "A dark and treacherous maze of ancient ruins, filled with traps, puzzles, and dangerous creatures. Only the bravest and most skilled adventurers will be able to navigate the dangers and find the treasure.";
        world_29.worldStory = "The place is said to be the final resting place of a powerful sorcerer who was buried with his treasure. Many brave adventurers have set out to explore the ruins and claim the treasure for themselves, but the Dungeon is not just a simple tomb. It is a complex maze of corridors and rooms, each filled with deadly traps and monsters. The sorcerer was known for his powerful magic, and he has left behind powerful spells and enchantments to protect his treasure from looters. Only those who can outsmart the traps and overcome the monsters will be able to find the treasure and claim it as their own";

        World_Data world_30 = world.worlds[30];

        world_30.level = 31;
        world_30.windowImage = heroesData.data[30].icon;
        world_30.HeroToUnlock = heroesData.data[30].charaterPrefab;
        world_30.Background = heroesData.data[30].world.worldBackgroundImage;
        world_30.worldTitle = "The High Sea";
        world_30.worldActualName = "Pirates 2";
        world_30.WorldUse = 1;
        world_30.worldDescription = "A vast ocean filled with treacherous storms, hidden treasure and rival pirate crews";
        world_30.worldStory = "In the Golden Age of Piracy, the High Seas were a lawless place where only the strongest and most cunning could survive. The player takes on the role of a pirate captain, leading their crew on daring raids and navigating dangerous waters in search of treasure and fame. Along the way, they must battle rival pirate crews, outsmart naval officers and overcome deadly storms to ultimately become the most powerful pirate on the seas";

        World_Data world_31 = world.worlds[31];

        world_31.level = 32;
        world_31.windowImage = heroesData.data[31].icon;
        world_31.HeroToUnlock = heroesData.data[31].charaterPrefab;
        world_31.Background = heroesData.data[31].world.worldBackgroundImage;
        world_31.worldTitle = "Treasure Island";
        world_31.worldActualName = "Pirates 2";
        world_31.WorldUse = 2;
        world_31.worldDescription = "A mysterious island filled with hidden treasures, dangerous creatures, and rival pirate crews";
        world_31.worldStory = "For centuries, rumors have circulated of a legendary island in the middle of the Caribbean Sea, home to vast treasures and untold riches. But the island is also said to be cursed, guarded by deadly creatures and haunted by the spirits of past pirates who have met their fate there. The player takes on the role of a young pirate, eager to uncover the secrets of Treasure Island and claim the treasure for themselves. They must navigate treacherous waters, battle rival pirate crews and outsmart the island's deadly inhabitants in order to uncover the treasure and become the wealthiest pirate on the seas";

        World_Data world_32 = world.worlds[32];

        world_32.level = 33;
        world_32.windowImage = heroesData.data[32].icon;
        world_32.HeroToUnlock = heroesData.data[32].charaterPrefab;
        world_32.Background = heroesData.data[32].world.worldBackgroundImage;
        world_32.worldTitle = "Land of Samurai";
        world_32.worldActualName = "Samurai 2";
        world_32.WorldUse = 1;
        world_32.worldDescription = "A land ruled by powerful samurai, where honor and duty are of the utmost importance";
        world_32.worldStory = "In feudal Japan, the samurai were the ruling class. They were skilled warriors and held a great deal of power and prestige. The player takes on the role of a young samurai, who is just starting out in the world of the samurai. The player must navigate the complex political landscape, battle rival samurai and outsmart enemies in order to rise through the ranks and ultimately become the most powerful and respected samurai in all of Japan";

        World_Data world_33 = world.worlds[33];

        world_33.level = 34;
        world_33.windowImage = heroesData.data[33].icon;
        world_33.HeroToUnlock = heroesData.data[33].charaterPrefab;
        world_33.Background = heroesData.data[33].world.worldBackgroundImage;
        world_33.worldTitle = "The Level 34";
        world_33.worldActualName = "Samurai 2";
        world_33.WorldUse = 2;
        world_33.worldDescription = "";
        world_33.worldStory = "";

        World_Data world_34 = world.worlds[34];

        world_34.level = 35;
        world_34.windowImage = heroesData.data[34].icon;
        world_34.HeroToUnlock = heroesData.data[34].charaterPrefab;
        world_34.Background = heroesData.data[34].world.worldBackgroundImage;
        world_34.worldTitle = "The Level 35";
        world_34.worldActualName = "Dungeon 4";
        world_34.WorldUse = 1;
        world_34.worldDescription = "";
        world_34.worldStory = "";

        World_Data world_35 = world.worlds[35];

        world_35.level = 36;
        world_35.windowImage = heroesData.data[35].icon;
        world_35.HeroToUnlock = heroesData.data[35].charaterPrefab;
        world_35.Background = heroesData.data[35].world.worldBackgroundImage;
        world_35.worldTitle = "The Level 36";
        world_35.worldActualName = "Dungeon 4";
        world_35.WorldUse = 2;
        world_35.worldDescription = "";
        world_35.worldStory = "";

        World_Data world_36 = world.worlds[36];

        world_36.level = 37;
        world_36.windowImage = heroesData.data[36].icon;
        world_36.HeroToUnlock = heroesData.data[36].charaterPrefab;
        world_36.Background = heroesData.data[36].world.worldBackgroundImage;
        world_36.worldTitle = "The Bank Heist";
        world_36.worldActualName = "Heist";
        world_36.WorldUse = 1;
        world_36.worldDescription = "A high-stakes situation inside a busy bank, where a group of armed robbers have taken hostages and are demanding money";
        world_36.worldStory = "It was a chaotic scene inside the bank as the robbers stormed in, shouting and brandishing their weapons. The employees and customers were terrified, unsure of what to do as the robbers demanded that they hand over all the money in the bank. The gang leader tried to maintain some control over the situation, urging his fellow robbers to keep calm. But tensions were high and it was clear that the situation could turn violent at any moment. As the bank was being looted, the hostages waited anxiously for help to arrive. They knew that time was of the essence and they prayed for the police to come quickly. Finally, the sound of sirens could be heard approaching in the distance. The SWAT team had arrived and they were taking charge of the situation. The hostages held their breath, hoping that the officers would be able to resolve the situation peacefully and bring the robbers to justice.";

        World_Data world_37 = world.worlds[37];

        world_37.level = 38;
        world_37.windowImage = heroesData.data[37].icon;
        world_37.HeroToUnlock = heroesData.data[37].charaterPrefab;
        world_37.Background = heroesData.data[37].world.worldBackgroundImage;
        world_37.worldTitle = "The Level 38";
        world_37.worldActualName = "Heist";
        world_37.WorldUse = 2;
        world_37.worldDescription = "";
        world_37.worldStory = "";

        World_Data world_38 = world.worlds[38];

        world_38.level = 39;
        world_38.windowImage = heroesData.data[38].icon;
        world_38.HeroToUnlock = heroesData.data[38].charaterPrefab;
        world_38.Background = heroesData.data[38].world.worldBackgroundImage;
        world_38.worldTitle = "Lost Jungle";
        world_38.worldActualName = "Adventure 3";
        world_38.WorldUse = 1;
        world_38.worldDescription = "A treacherous and uncharted jungle filled with dangerous wildlife and ancient ruins";
        world_38.worldStory = "Deep in the heart of the jungle lies a lost civilization, hidden for centuries by dense foliage and deadly creatures. The player takes on the role of an explorer, venturing deep into the jungle in search of this lost civilization and the treasures it holds. Along the way, the player must navigate treacherous terrain, fend off deadly creatures and uncover the secrets of the lost civilization, all while trying to stay alive in one of the most inhospitable places on Earth.";

        World_Data world_39 = world.worlds[39];

        world_39.level = 40;
        world_39.windowImage = heroesData.data[39].icon;
        world_39.HeroToUnlock = heroesData.data[39].charaterPrefab;
        world_39.Background = heroesData.data[39].world.worldBackgroundImage;
        world_39.worldTitle = "The Misty Mountains";
        world_39.worldActualName = "Adventure 3";
        world_39.WorldUse = 2;
        world_39.worldDescription = "A serene and peaceful place, home to a variety of rare and exotic plants that hold powerful healing properties";
        world_39.worldStory = "The Misty Mountains is a mystical place, hidden deep in the heart of nature. It is home to a variety of rare and exotic plants that hold powerful healing properties. The player takes on the role of a healer, who has been called upon to journey into the forest and collect the plants necessary to heal a plague that is sweeping through the land. Along the way, the player must navigate treacherous terrain, fend off dangerous creatures and overcome powerful obstacles to collect the necessary ingredients. The fate of the land rests on the shoulders of the player, and they must use all of their skills and knowledge to heal the people and save the kingdom.";

        World_Data world_40 = world.worlds[40];

        world_40.level = 41;
        world_40.windowImage = heroesData.data[40].icon;
        world_40.HeroToUnlock = heroesData.data[40].charaterPrefab;
        world_40.Background = heroesData.data[40].world.worldBackgroundImage;
        world_40.worldTitle = "The Level 41";
        world_40.worldActualName = "BattleRoyale 3";
        world_40.WorldUse = 1;
        world_40.worldDescription = "";
        world_40.worldStory = "";

        World_Data world_41 = world.worlds[41];

        world_41.level = 42;
        world_41.windowImage = heroesData.data[41].icon;
        world_41.HeroToUnlock = heroesData.data[41].charaterPrefab;
        world_41.Background = heroesData.data[41].world.worldBackgroundImage;
        world_41.worldTitle = "The Level 42";
        world_41.worldActualName = "BattleRoyale 3";
        world_41.WorldUse = 2;
        world_41.worldDescription = "";
        world_41.worldStory = "";

        World_Data world_42 = world.worlds[42];

        world_42.level = 43;
        world_42.windowImage = heroesData.data[42].icon;
        world_42.HeroToUnlock = heroesData.data[42].charaterPrefab;
        world_42.Background = heroesData.data[42].world.worldBackgroundImage;
        world_42.worldTitle = "The Level 43";
        world_42.worldActualName = "City 3";
        world_42.WorldUse = 1;
        world_42.worldDescription = "";
        world_42.worldStory = "";

        World_Data world_43 = world.worlds[43];

        world_43.level = 44;
        world_43.windowImage = heroesData.data[43].icon;
        world_43.HeroToUnlock = heroesData.data[43].charaterPrefab;
        world_43.Background = heroesData.data[43].world.worldBackgroundImage;
        world_43.worldTitle = "The Level 44";
        world_43.worldActualName = "City 3";
        world_43.WorldUse = 2;
        world_43.worldDescription = "";
        world_43.worldStory = "";

        World_Data world_44 = world.worlds[44];

        world_44.level = 45;
        world_44.windowImage = heroesData.data[44].icon;
        world_44.HeroToUnlock = heroesData.data[44].charaterPrefab;
        world_44.Background = heroesData.data[44].world.worldBackgroundImage;
        world_44.worldTitle = "Ancient Dungeon";
        world_44.worldActualName = "Dungeon 3";
        world_44.WorldUse = 1;
        world_44.worldDescription = "A treacherous, underground labyrinth filled with deadly traps, powerful artifacts, and untold riches";
        world_44.worldStory = "The ancient dungeon was built by a powerful sorcerer to protect his treasures and artifacts from thieves and bandits. Over time, the sorcerer's spells faded and the dungeon was forgotten, only to be rediscovered by a group of adventurers seeking to test their mettle against the challenges within.";

        World_Data world_45 = world.worlds[45];

        world_45.level = 46;
        world_45.windowImage = heroesData.data[45].icon;
        world_45.HeroToUnlock = heroesData.data[45].charaterPrefab;
        world_45.Background = heroesData.data[45].world.worldBackgroundImage;
        world_45.worldTitle = "The Level 46";
        world_45.worldActualName = "Dungeon 3";
        world_45.WorldUse = 2;
        world_45.worldDescription = "";
        world_45.worldStory = "";

        World_Data world_46 = world.worlds[46];

        world_46.level = 47;
        world_46.windowImage = heroesData.data[46].icon;
        world_46.HeroToUnlock = heroesData.data[46].charaterPrefab;
        world_46.Background = heroesData.data[46].world.worldBackgroundImage;
        world_46.worldTitle = "The Level 47";
        world_46.worldActualName = "Knights 2";
        world_46.WorldUse = 1;
        world_46.worldDescription = "";
        world_46.worldStory = "";

        World_Data world_47 = world.worlds[47];

        world_47.level = 48;
        world_47.windowImage = heroesData.data[47].icon;
        world_47.HeroToUnlock = heroesData.data[47].charaterPrefab;
        world_47.Background = heroesData.data[47].world.worldBackgroundImage;
        world_47.worldTitle = "The Level 48";
        world_47.worldActualName = "Knights 2";
        world_47.WorldUse = 2;
        world_47.worldDescription = "";
        world_47.worldStory = "";

        World_Data world_48 = world.worlds[48];

        world_48.level = 49;
        world_48.windowImage = heroesData.data[48].icon;
        world_48.HeroToUnlock = heroesData.data[48].charaterPrefab;
        world_48.Background = heroesData.data[48].world.worldBackgroundImage;
        world_48.worldTitle = "The Level 49";
        world_48.worldActualName = "Pirates 3";
        world_48.WorldUse = 1;
        world_48.worldDescription = "";
        world_48.worldStory = "";

        World_Data world_49 = world.worlds[49];

        world_49.level = 50;
        world_49.windowImage = heroesData.data[49].icon;
        world_49.HeroToUnlock = heroesData.data[49].charaterPrefab;
        world_49.Background = heroesData.data[49].world.worldBackgroundImage;
        world_49.worldTitle = "The Level 50";
        world_49.worldActualName = "Pirates 3";
        world_49.WorldUse = 2;
        world_49.worldDescription = "";
        world_49.worldStory = "";

        World_Data world_50 = world.worlds[50];

        world_50.level = 51;
        world_50.windowImage = heroesData.data[50].icon;
        world_50.HeroToUnlock = heroesData.data[50].charaterPrefab;
        world_50.Background = heroesData.data[50].world.worldBackgroundImage;
        world_50.worldTitle = "The Level 51";
        world_50.worldActualName = "Samurai 3";
        world_50.WorldUse = 1;
        world_50.worldDescription = "";
        world_50.worldStory = "";

        World_Data world_51 = world.worlds[51];

        world_51.level = 52;
        world_51.windowImage = heroesData.data[51].icon;
        world_51.HeroToUnlock = heroesData.data[51].charaterPrefab;
        world_51.Background = heroesData.data[51].world.worldBackgroundImage;
        world_51.worldTitle = "The Level 52";
        world_51.worldActualName = "Samurai 3";
        world_51.WorldUse = 2;
        world_51.worldDescription = "";
        world_51.worldStory = "";

        World_Data world_52 = world.worlds[52];

        world_52.level = 53;
        world_52.windowImage = heroesData.data[52].icon;
        world_52.HeroToUnlock = heroesData.data[52].charaterPrefab;
        world_52.Background = heroesData.data[52].world.worldBackgroundImage;
        world_52.worldTitle = "The Level 53";
        world_52.worldActualName = "SciFiCity 2";
        world_52.WorldUse = 1;
        world_52.worldDescription = "";
        world_52.worldStory = "";

        World_Data world_53 = world.worlds[53];

        world_53.level = 54;
        world_53.windowImage = heroesData.data[53].icon;
        world_53.HeroToUnlock = heroesData.data[53].charaterPrefab;
        world_53.Background = heroesData.data[53].world.worldBackgroundImage;
        world_53.worldTitle = "The Level 54";
        world_53.worldActualName = "SciFiCity 2";
        world_53.WorldUse = 2;
        world_53.worldDescription = "";
        world_53.worldStory = "";

        World_Data world_54 = world.worlds[54];

        world_54.level = 55;
        world_54.windowImage = heroesData.data[54].icon;
        world_54.HeroToUnlock = heroesData.data[54].charaterPrefab;
        world_54.Background = heroesData.data[54].world.worldBackgroundImage;
        world_54.worldTitle = "Viking's Fjord";
        world_54.worldActualName = "Vikings 2";
        world_54.WorldUse = 1;
        world_54.worldDescription = "A rugged and wild land of ice and snow, home to fierce Viking warriors and ancient Norse gods";
        world_54.worldStory = "The Viking's Fjord is a land of harsh winters and fierce storms, but also a land of great beauty and adventure. The player takes on the role of a young Viking warrior, who must prove themselves worthy to join the legendary Viking warband, the Shield-Bearers. The player will embark on raids, battles and quest to gain glory and honor, and ultimately, to become a true Shield-Bearer. Along the way, the player will encounter fierce enemies, earn the favor of the gods, and master the art of the Viking warrior";


        World_Data world_55 = world.worlds[55];

        world_55.level = 56;
        world_55.windowImage = heroesData.data[55].icon;
        world_55.HeroToUnlock = heroesData.data[55].charaterPrefab;
        world_55.Background = heroesData.data[55].world.worldBackgroundImage;
        world_55.worldTitle = "The Level 56";
        world_55.worldActualName = "Vikings 2";
        world_55.WorldUse = 2;
        world_55.worldDescription = "";
        world_55.worldStory = "";

        World_Data world_56 = world.worlds[56];

        world_56.level = 57;
        world_56.windowImage = heroesData.data[56].icon;
        world_56.HeroToUnlock = heroesData.data[56].charaterPrefab;
        world_56.Background = heroesData.data[56].world.worldBackgroundImage;
        world_56.worldTitle = "The Level 57";
        world_56.worldActualName = "Western 2";
        world_56.WorldUse = 1;
        world_56.worldDescription = "";
        world_56.worldStory = "";

        World_Data world_57 = world.worlds[57];

        world_57.level = 58;
        world_57.windowImage = heroesData.data[57].icon;
        world_57.HeroToUnlock = heroesData.data[57].charaterPrefab;
        world_57.Background = heroesData.data[57].world.worldBackgroundImage;
        world_57.worldTitle = "The Level 58";
        world_57.worldActualName = "Western 2";
        world_57.WorldUse = 2;
        world_57.worldDescription = "";
        world_57.worldStory = "";

        World_Data world_58 = world.worlds[58];

        world_58.level = 59;
        world_58.windowImage = heroesData.data[58].icon;
        world_58.HeroToUnlock = heroesData.data[58].charaterPrefab;
        world_58.Background = heroesData.data[58].world.worldBackgroundImage;
        world_58.worldTitle = "The Level 59";
        world_58.worldActualName = "Pirates 4";
        world_58.WorldUse = 1;
        world_58.worldDescription = "";
        world_58.worldStory = "";

        World_Data world_59 = world.worlds[59];

        world_59.level = 60;
        world_59.windowImage = heroesData.data[59].icon;
        world_59.HeroToUnlock = heroesData.data[59].charaterPrefab;
        world_59.Background = heroesData.data[59].world.worldBackgroundImage;
        world_59.worldTitle = "The Level 60";
        world_59.worldActualName = "Pirates 4";
        world_59.WorldUse = 2;
        world_59.worldDescription = "";
        world_59.worldStory = "";
    }

    private void AllItems ()
    {
        world.AllItems.Clear();

        foreach (StatEnhancerItem s in heroesData.itemsData)
        {
            if (s.isGrayOut == true) 
            {
                world.AllItems.Add(s);
            }
        }

        foreach (Consumable_Item c in heroesData.consumable_Items) 
        {
            world.AllItems.Add(c);
        }
    }

    private void SetBossIds()
    {
        var bossIndex = 15;

        for (int i = 1; i < heroesData.data.Count + 1; i++) 
        {
            heroesData.data[i - 1].world.bossID = villainsData.Data[bossIndex].villainId;

            if (i % 2 == 0)
            {
                bossIndex++;
            }
        }

        print(bossIndex + "ddddddddd");
    }

    private void SetLevelIds()
    {
        for (int i = 1; i <= heroesData.data.Count; i++)
        {
            heroesData.data[i - 1].world.level = i;
        }
    }
}
