using System;
using System.Reflection.Emit;

namespace CasoPratico2_ImpressaoDeItens
{
    /*
     * 
     * Exercicio 2 - Impressão de Itens
     * Realizado por: Bruno Silva
     * Formando do curso: Desenvolvimento de Videojogos 2D com Unity
     * 
     * To Do:
     * 1. Declarar estruturas "Struct" para representar os itens da loja:   1. Weapons    (Armas)
     *                                                                      2. Potions    (Poções)
     *                                                                      3. Clothes    (Roupas)
     *                                                                      4. Food       (Comida)
     *                                                                      5. Companions (Companheiros)
     *
     *1.1 Cada estrutura deve conter pelo menos os seguintes campos: Name        (Nome)
     *                                                               Description (Descrição) 
     *                                                               Price       (Preço)
     *    
     *1.3 Criar pelo menos cinco itens em cada estrutura do ponto 1.  
     *2.  Declarar variáveis globais para armazenar o nome do jogador e as estruturas dos itens.
     *2.2 Declarar funções para print das informações dos itens e suas estatísticas.
     *3.  Implementar uma função para popular as estruturas com os itens da loja.
     *4.  Implementar uma função para dar as boas vindas ao jogador e impigir logo em seguida que veja a loja.
     *5.  Implementar uma função para mostrar os itens da loja, permitindo ao jogador escolher qual categoria de itens deseja ver.
     *5.1  A função deve exibir os itens da categoria escolhida, incluindo nome, descrição e preço.
     *5.2  A função deve permitir que o jogador escolha outra categoria ou saia da loja.
     *5.3  Caso o jogador escolha sair da loja, sem antes ter visto todas as lojas o programa deve impigir ao utilizador ver as lojas 
     *                                                                                                            (que ainda não visitou).     
     *6. Manter todo o código em uma única classe "Program".
     *
     *Notas de Melhoria:
     *1. Adicionado uma Introdução inicial para aceitação do nome do utilizador.
     *2. Adicionadas mais 'Structs' para representar diferentes categorias de itens na loja. Structs: Clothes, Food, Companions.
     *3. Adicionadas mais propriedades às structs existentes para representar melhor os atributos dos itens.
     *4. Adicionadas funções a cada estrutura para mostrar os itens e suas estatísticas para cada categoria. Funções: Print[StrucName]Info();  Print[StrucName]Stats();
     *5. Corrigido o erro que encerrava o programa caso o input do utilizador fosse qualquer valor diferente de um int. Função OpenShop();
     *6. Removida a questão ao utilizador se está interessado em comprar, obrigando o utilizador a visualizar obrigatóriamente o menu principal. Função WelcomeUserToShop();                                                                                       
     *7. Separação da população das estruturas individualmente, ao invés de uma unica função para popular tudo. Alterada Função FillShopItems();
     *                                                                          e adicionadas as Funções: FillShopWeapons(); 
     *                                                                                                    FillShopPotions();
     *                                                                                                    FillShopClothes();
     *                                                                                                    FillShopFood();
     *                                                                                                    FillShopCompanions();
     *                                                                                                    
     *8. Melhoria da Função OpenShop() para receber input do utilizador para navegar nas várias lojas até selecionar opção de fechar programa.
     *9. Adicionada a função de limpeza da consola. Função CleanConsole();
     *10. Adicionada a função de tempo de espera. Função WaitingTime();
     *11 Foram actualizados todos os comentários do programa.
    */

    internal class Program
    {
        //Variaveis Globais
        public static string PLAYER_NAME;

        static Weapons   wps1, wps2, wps3, wps4, wps5;
        static Potions   ptn1, ptn2, ptn3, ptn4, ptn5;
        static Clothes   clo1, clo2, clo3, clo4, clo5;
        static Food      fod1, fod2, fod3, fod4, fod5;
        static Companions cmp1, cmp2, cmp3, cmp4, cmp5;

        public struct Weapons
        {
            //Estrutura para representar os itens da loja de armas
            public string name;
            public string description;
            
            public int price;
            public int attack;
            public int speed;
            public int durability;
            public int level;

            //Funções relacionadas com a impressão dos itens da loja
            public void PrintWeaponsInfo()
            {
                Console.WriteLine($"{name} - Price: {price}c");
            }

            public void PrintWeaponStats()
            {
                Console.WriteLine($"{name} - {description} \n\nStats: \nATK: {attack,2} |\nSPD: {speed,2} |\nDUR: {durability,2} |\nLVL: {level,2} |");
            }
        }

        public struct Potions
        {
            public string name;
            public string description;

            public int price;
            public int hpregen;
            public int mnregen;
            public int toxicity;
            public int duration;

            //Funções relacionadas com a impressão dos itens da loja
            public void PrintPotionsInfo()
            {
                Console.WriteLine($"{name} - Price: {price}c");
            }

            public void PrintPotionStats()
            {
                Console.WriteLine($"{name} - {description} \n\nStats: \nHpRen: {hpregen,2}p/s |\nMnRen: {mnregen,2}p/s |\nTXC: {toxicity,4} |\nDUR: {duration,3}s |");
            }
        }

        public struct Clothes
        {
            public string name;
            public string description;

            public int price;
            public int armor;
            public int defence;
            public int durability;
            public int level;

            //Funções relacionadas com a impressão dos itens da loja
            public void PrintClothesInfo()
            {
                Console.WriteLine($"{name} - Price: {price}c");
            }

            public void PrintClothingStats()
            {
                Console.WriteLine($"{name} - {description} \n\nStats: \nAMR: {armor,2} |\nDEF: {defence,2} |\nDUR: {durability,2} |\nLVL: {level,2} |");
            }
        }

        public struct Food
        {
            public string name;
            public string description;

            public int price;
            public int hpregen;
            public int mnregen;
            public int stamina;
            public int duration;

            //Funções relacionadas com a impressão dos itens da loja
            public void PrintFoodsInfo()
            {
                Console.WriteLine($"{name} - Price: {price}c");
            }

            public void PrintFoodStats()
            {
                Console.WriteLine($"{name} - {description} \n\nStats: \nHpRen: {hpregen,2}p/s |\nMnRen: {mnregen,2}p/s |\nSTM: {stamina,4}p/s |\nDUR: {duration,3}s |");
            }
        }

        public struct Companions
        {
            public string name;
            public string description;

            public int price;
            public int attack;
            public int defence;
            public int loyalty;
            public int level;

            //Funções relacionadas com a impressão dos itens da loja
            public void PrintCompanionsInfo()
            {
                Console.WriteLine($"{name} - Price: {price}c");
            }

            public void PrintCompanionStats()
            {
                Console.WriteLine($"{name} - {description} \n\nStats: \nATK: {attack,2} |\nDEF: {defence,2} |\nLOY: {loyalty,2} |\nLVL: {level,2} |");
            }
        }

        static void Main(string[] args)
        {
            StartingSchene();
            FillShopItems();
            OpenShop();
        }       

        public static void StartingSchene()
        {
            //Função para mostrar a cena inicial do jogo
            Console.WriteLine("Stranger: Hey! Psst...\n");
            WaitingTime(500); // Simula tempo de espera 0,5 segundos
            Console.WriteLine("Who..? Me..?\n");
            WaitingTime(500);
            Console.WriteLine("Stranger: Yes! You...\n");
            PressAnyKeyToContinue();
            CleanConsole();
            Console.WriteLine("Stranger: NAME, quick! I don't do this for everyone.\n");
            WaitingTime(500);
            Console.WriteLine("Ah... My name is: ");
            WaitingTime(500);
            PLAYER_NAME = Console.ReadLine();
        }

        private static void FillShopItems() 
        {
            //Função para popular as structs de todos os itens da loja
            FillShopWeapons();
            FillShopPotions();
            FillShopClothes();
            FillShopFood();
            FillShopCompanions();

        }

        private static void FillShopWeapons()
        {
            //Função para popular as structs de Weapons com 5 itens, descrição e preços
            wps1 = new Weapons();
            wps2 = new Weapons();
            wps3 = new Weapons();
            wps4 = new Weapons();
            wps5 = new Weapons();

            wps1.name = "Brogromir Sword";
            wps1.description = "A Sword of an ancient warrior";
            wps1.price = 100;
            wps1.attack = 5;
            wps1.speed = 3;
            wps1.durability =7;
            wps1.level =2;

            wps2.name = "Lengonlas Bow";
            wps2.description = "A bow crafted with the best caribbean wood";
            wps2.price = 70;
            wps2.attack = 7;
            wps2.speed = 2;
            wps2.durability = 4;
            wps2.level = 4;

            wps3.name = "Grindalf Le Gray Staff";
            wps3.description = "A stick that have no use";
            wps3.price = 315;
            wps3.attack = 1;
            wps3.speed = 10;
            wps3.durability = 6;
            wps3.level = 9;


            wps4.name = "Fimfly The Short Legs Axe";
            wps4.description = "An axe that cuts wood like no other tool";
            wps4.price = 208;
            wps4.attack = 3;
            wps4.speed = 7;
            wps4.durability = 9;
            wps4.level = 1;

            wps5.name = "Arpagone The Mighty Shield";
            wps5.description = "An unbreakable shield";
            wps5.price = 98;
            wps5.attack = 1;
            wps5.speed = 2;
            wps5.durability = 10;
            wps5.level = 7;

        }

        private static void FillShopPotions()
        {
            //Função para popular as structs de Potions com 5 itens, descrição e preços
            ptn1 = new Potions();
            ptn2 = new Potions();
            ptn3 = new Potions();
            ptn4 = new Potions();
            ptn5 = new Potions();

            ptn1.name = "Potion of Life";
            ptn1.description = "A potion that restores health";
            ptn1.price = 50;
            ptn1.hpregen = 9;
            ptn1.mnregen = 2;
            ptn1.toxicity = 1;
            ptn1.duration = 15;

            ptn2.name = "Potion of Great Power";
            ptn2.description = "A potion that increases your strengh";
            ptn2.price = 150;
            ptn2.hpregen = 1;
            ptn2.mnregen = 10;
            ptn2.toxicity = 2;
            ptn2.duration = 15;

            ptn3.name = "Potion Of The Naked Eye";
            ptn3.description = "A potion that makes you invisible";
            ptn3.price = 200;
            ptn3.hpregen = 0;
            ptn3.mnregen = 0;
            ptn3.toxicity = 7;
            ptn3.duration = 30;

            ptn4.name = "Potion Of Great Plans";
            ptn4.description = "A potion that increases your intelligence";
            ptn4.price = 999;
            ptn4.hpregen = 0;
            ptn4.mnregen = 0;
            ptn4.toxicity = 9;
            ptn4.duration = 45;

            ptn5.name = "Potion Of Weak Legs";
            ptn5.description = "A potion that increases your jumping";
            ptn5.price = 45;
            ptn5.hpregen = 0;
            ptn5.mnregen = 0;
            ptn5.toxicity = 3;
            ptn5.duration = 20;
        }

        private static void FillShopClothes()
        {
            //Função para popular as structs de Clothes com 5 itens, descrição e preços
            clo1 = new Clothes();
            clo2 = new Clothes();
            clo3 = new Clothes();
            clo4 = new Clothes();
            clo5 = new Clothes();

            clo1.name = "Hunter's Hood";
            clo1.description = "A dark hood, perfect for blending into the night";
            clo1.price = 220;
            clo1.armor = 1;
            clo1.defence = 3;
            clo1.durability = 4;
            clo1.level = 2;

            clo2.name = "Street Rags";
            clo2.description = "Tattered clothing, perfect for disguise or going unnoticed";
            clo2.price = 50;
            clo2.armor = 1;
            clo2.defence = 1;
            clo2.durability = 2;
            clo2.level = 1;

            clo3.name = "Merchant's Attire";
            clo3.description = "Clean clothes full of usefull pockets, ideal for negociators";
            clo3.price = 300;
            clo3.armor = 2;
            clo3.defence = 3;
            clo3.durability = 5;
            clo3.level = 2;

            clo4.name = "Shadow Boots";
            clo4.description = "Lightweight boots that barely make a sound, great for stealth";
            clo4.price = 400;
            clo4.armor = 1;
            clo4.defence = 2;
            clo4.durability = 4;
            clo4.level = 2;

            clo5.name = "Silken Tunic";
            clo5.description = "A fine and elegant tunic but not very durable";
            clo5.price = 180;
            clo5.armor = 1;
            clo5.defence = 2;
            clo5.durability = 3;
            clo5.level = 1;
        }

        private static void FillShopFood()
        {
            //Função para popular as structs de Food com 5 itens, descrição e preços
            fod1 = new Food();
            fod2 = new Food();
            fod3 = new Food();
            fod4 = new Food();
            fod5 = new Food();

            fod1.name = "Cheese";
            fod1.description = "Aged cheese, rich in flavour";
            fod1.price = 50;
            fod1.hpregen = 15;
            fod1.mnregen = 8;
            fod1.stamina = 3;
            fod1.duration = 7;

            fod2.name = "Salted Fish";
            fod2.description = "Preserved fish, keeps well but tastes a bit bland";
            fod2.price = 80;
            fod2.hpregen = 20;
            fod2.mnregen = 15;
            fod2.stamina = 3;
            fod2.duration = 9;

            fod3.name = "Elver Bread";
            fod3.description = "Light, airy bread, magically infused to restore health quickly";
            fod3.price = 400;
            fod3.hpregen = 40;
            fod3.mnregen = 35;
            fod3.stamina = 4;
            fod3.duration = 30;

            fod4.name = "Roasted Chicken";
            fod4.description = "A perfectly roasted bird, restores energy well";
            fod4.price = 120;
            fod4.hpregen = 25;
            fod4.mnregen = 20;
            fod4.stamina = 4;
            fod4.duration = 12;

            fod5.name = "Golden Apple";
            fod5.description = "Rare fruit said to boost vitality and energy";
            fod5.price = 800;
            fod5.hpregen = 50;
            fod5.mnregen = 40;
            fod5.stamina = 10;
            fod5.duration = 30;
        }

        private static void FillShopCompanions()
        {
            //Função para popular as structs de Companions com 5 itens, descrição e preços
            cmp1 = new Companions();
            cmp2 = new Companions();
            cmp3 = new Companions();
            cmp4 = new Companions();
            cmp5 = new Companions();

            cmp1.name = "Shadowfang";
            cmp1.description = "A cunning wolf, fierce and loyal";
            cmp1.price = 520;
            cmp1.attack = 8;
            cmp1.defence = 6;
            cmp1.loyalty = 9;
            cmp1.level = 5;

            cmp2.name = "Emberclaw";
            cmp2.description = "A powerful tiger with sharp claws and keen instinccts";
            cmp2.price = 610;
            cmp2.attack = 9;
            cmp2.defence = 5;
            cmp2.loyalty = 7;
            cmp2.level = 5;

            cmp3.name = "Skyrider";
            cmp3.description = "A vigilant hawk, quick and precise from above";
            cmp3.price = 670;
            cmp3.attack = 5;
            cmp3.defence = 4;
            cmp3.loyalty = 8;
            cmp3.level = 3;

            cmp4.name = "Stonehide";
            cmp4.description = "A massive bear, slow but nearly unstoppable in defence";
            cmp4.price = 740;
            cmp4.attack = 7;
            cmp4.defence = 8;
            cmp4.loyalty = 7;
            cmp4.level = 5;

            cmp5.name = "Quickpaw";
            cmp5.description = "A sly fox, excellent at dogging and scouting";
            cmp5.price = 490;
            cmp5.attack = 8;
            cmp5.defence = 6;
            cmp5.loyalty = 6;
            cmp5.level = 10;
        }

        public static void OpenShop()
        {
            //Função para mostrar o menu da loja e permitir ao jogador escolher a categoria de itens que deseja ver
            //Variaveis Locais
            string userInput;

            CleanConsole();
            Console.WriteLine("Choose a number from 1 to 5?\n1. Weapons\n2. Potions\n3. Clothes\n4. Food\n5. Companions\n\n0. Go Away (Close Program)");
            do
            {                
                userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1": //Abre Loja das Weapons
                        CleanConsole();
                        ShowShopWeapons(userInput);
                        break;
                    case "2"://Abre Loja das Potions
                        CleanConsole();
                        ShowShopPotions(userInput);
                        break;
                    case "3"://Abre Loja das Clothes
                        CleanConsole();
                        ShowShopClothes(userInput);
                        break;
                    case "4"://Abre Loja da Food
                        CleanConsole();
                        ShowShopFood(userInput);
                        break;
                    case "5"://Abre Loja dos Companions
                        CleanConsole();
                        ShowShopCompanions(userInput);
                        break;
                    case "0"://Fecha o Programa
                        Console.WriteLine("Exiting Game...");
                        WaitingTime(1000);
                        CloseShop();
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                        PressAnyKeyToContinue();
                        OpenShop();
                        break;
                } 
            } while (userInput != "0");
        }

        public static void CloseShop()
        {
            //Função que informa que a loja foi fechada
            Console.WriteLine($"\nShop is Closed! In this case see you next time and good luck with your quest {PLAYER_NAME}!");
            Console.WriteLine("Exercicio realizado por Bruno Silva");
            Console.WriteLine("Formando do curso: Desenvolvimento de Videojogos 2D com Unity");            
        }

        public static void ShowShopWeapons(string input)
        {
            //Funcção para mostrar os items da loja de armas            

            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("List of Weapons: (Choose an option from 1 to 5)");
                Console.Write($"1. "); wps1.PrintWeaponsInfo();
                Console.Write($"2. "); wps2.PrintWeaponsInfo();
                Console.Write($"3. "); wps3.PrintWeaponsInfo();
                Console.Write($"4. "); wps4.PrintWeaponsInfo();
                Console.Write($"5. "); wps5.PrintWeaponsInfo();
                Console.WriteLine($"\n0. Go Back To Main Menu");

                input = Console.ReadLine();

                //Switch para Mostrar Informação do Item selecionado
                switch (input)
                {

                    case "1":
                        CleanConsole();
                        ShowWeaponsStatistics(input);
                        break;
                    case "2":
                        CleanConsole();
                        ShowWeaponsStatistics(input);
                        break;
                    case "3":
                        CleanConsole();
                        ShowWeaponsStatistics(input);
                        break;
                    case "4":
                        CleanConsole();
                        ShowWeaponsStatistics(input);
                        break;
                    case "5":
                        CleanConsole();
                        ShowWeaponsStatistics(input);
                        break;
                    case "0":
                        Console.WriteLine("Exiting To Main Menu...");
                        WaitingTime(500);
                        OpenShop();
                        break;
                    default:
                        Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                        PressAnyKeyToContinue();
                        break;
                }
            }
            OpenShop();
        }

        public static void ShowWeaponsStatistics(string input)
        {
            //Funcção para mostrar os items da loja de armas
            //Variaveis Locais
            string userSubMenuInput;

            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("Weapon Details:");

                if(input == "1")
                {
                    wps1.PrintWeaponStats();
                }
                if (input == "2")
                {
                    wps2.PrintWeaponStats();
                }
                if (input == "3")
                {
                    wps3.PrintWeaponStats();
                }
                if(input == "4")
                {
                    wps4.PrintWeaponStats();
                }
                if(input == "5")
                {
                    wps5.PrintWeaponStats();
                }
                Console.WriteLine($"\n0. Go Back To Shop");

                userSubMenuInput = Console.ReadLine();
                
                if (userSubMenuInput != "0")
                {
                    Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                    PressAnyKeyToContinue();
                }
                else { ShowShopWeapons(input = ""); }
            }            
        }

        public static void ShowShopPotions(string input)
        {
            //Funcção para mostrar os items da loja de Poções
            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("List of Potions: (Choose an option from 1 to 5)");
                Console.Write($"1. ");ptn1.PrintPotionsInfo();
                Console.Write($"2. ");ptn2.PrintPotionsInfo();
                Console.Write($"3. ");ptn3.PrintPotionsInfo();
                Console.Write($"4. ");ptn4.PrintPotionsInfo();
                Console.Write($"5. ");ptn5.PrintPotionsInfo(); ;
                Console.WriteLine($"\n0. Go Back To Main Menu");

                input = Console.ReadLine();

                //Switch para Mostrar Informação do Item selecionado
                switch (input)
                {

                    case "1":
                        CleanConsole();
                        ShowPotionsStatistics(input);
                        break;
                    case "2":
                        CleanConsole();
                        ShowPotionsStatistics(input);
                        break;
                    case "3":
                        CleanConsole();
                        ShowPotionsStatistics(input);
                        break;
                    case "4":
                        CleanConsole();
                        ShowPotionsStatistics(input);
                        break;
                    case "5":
                        CleanConsole();
                        ShowPotionsStatistics(input);
                        break;
                    case "0":
                        Console.WriteLine("Go Back To Main Menu...");
                        WaitingTime(500);
                        OpenShop();
                        break;
                    default:
                        Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                        break;
                }
            }
            OpenShop();
        }

        public static void ShowPotionsStatistics(string input)
        {
            //Funcção para mostrar os items da loja de armas
            //Variaveis Locais
            string userSubMenuInput;

            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("Potion Details:");

                if (input == "1")
                {
                    ptn1.PrintPotionStats();
                }
                if (input == "2")
                {
                    ptn2.PrintPotionStats();
                }
                if (input == "3")
                {
                    ptn3.PrintPotionStats();
                }
                if (input == "4")
                {
                    ptn4.PrintPotionStats();
                }
                if (input == "5")
                {
                    ptn5.PrintPotionStats();
                }
                Console.WriteLine($"\n0. Go Back To Shop");

                userSubMenuInput = Console.ReadLine();

                if (userSubMenuInput != "0")
                {
                    Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                    PressAnyKeyToContinue();
                }
                else { ShowShopPotions(input = ""); }
            }
        }

        public static void ShowShopClothes(string input)
        {
            //Funcção para mostrar os items da loja de Roupas
            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("List of Clothes: (Choose an option from 1 to 5)");
                Console.Write($"1. "); clo1.PrintClothesInfo();
                Console.Write($"2. "); clo2.PrintClothesInfo();
                Console.Write($"3. "); clo3.PrintClothesInfo();
                Console.Write($"4. "); clo4.PrintClothesInfo();
                Console.Write($"5. "); clo5.PrintClothesInfo();
                Console.WriteLine($"\n0. Go Back To Main Menu");

                input = Console.ReadLine();

                //Switch para Mostrar Informação do Item selecionado
                switch (input)
                {
                    case "1":
                        CleanConsole();
                        ShowClothesStatistics(input);
                        break;
                    case "2":
                        CleanConsole();
                        ShowClothesStatistics(input);
                        break;
                    case "3":
                        CleanConsole();
                        ShowClothesStatistics(input);
                        break;
                    case "4":
                        CleanConsole();
                        ShowClothesStatistics(input);
                        break;
                    case "5":
                        CleanConsole();
                        ShowClothesStatistics(input);
                        break;
                    case "0":
                        Console.WriteLine("Go Back To Main Menu...");
                        WaitingTime(500);
                        OpenShop();
                        break;
                    default:
                        Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                        break;
                }
            }
            OpenShop();
        }

        public static void ShowClothesStatistics(string input)
        {
            //Funcção para mostrar os items da loja de armas
            //Variaveis Locais
            string userSubMenuInput;

            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("Clothing Details:");

                if (input == "1")
                {
                    clo1.PrintClothingStats();
                }
                if (input == "2")
                {
                    clo2.PrintClothingStats();
                }
                if (input == "3")
                {
                    clo3.PrintClothingStats();
                }
                if (input == "4")
                {
                    clo4.PrintClothingStats();
                }
                if (input == "5")
                {
                    clo5.PrintClothingStats();
                }
                Console.WriteLine($"\n0. Go Back To Shop");

                userSubMenuInput = Console.ReadLine();

                if (userSubMenuInput != "0")
                {
                    Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                    PressAnyKeyToContinue();
                }
                else { ShowShopClothes(input = ""); }
            }
        }

        public static void ShowShopFood(string input)
        {
            //Funcção para mostrar os items da loja de Comida
            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("List of Foods: (Choose an option from 1 to 5)");
                Console.Write($"1. "); fod1.PrintFoodsInfo();
                Console.Write($"2. "); fod2.PrintFoodsInfo();
                Console.Write($"3. "); fod3.PrintFoodsInfo();
                Console.Write($"4. "); fod4.PrintFoodsInfo();
                Console.Write($"5. "); fod5.PrintFoodsInfo();
                Console.WriteLine($"\n0. Exit Shop");

                input = Console.ReadLine();

                //Switch para Mostrar Informação do Item selecionado
                switch (input)
                {
                    case "1":
                        CleanConsole();
                        ShowFoodStatistics(input);
                        break;
                    case "2":
                        CleanConsole();
                        ShowFoodStatistics(input);
                        break;
                    case "3":
                        CleanConsole();
                        ShowFoodStatistics(input);
                        break;
                    case "4":
                        CleanConsole();
                        ShowFoodStatistics(input);
                        break;
                    case "5":
                        CleanConsole();
                        ShowFoodStatistics(input);
                        break;
                    case "0":
                        Console.WriteLine("Go Back To Main Menu...");
                        WaitingTime(500);
                        OpenShop();
                        break;
                    default:
                        Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                        break;
                }
            }
            OpenShop();
        }

        public static void ShowFoodStatistics(string input)
        {
            //Funcção para mostrar os items da loja de armas
            //Variaveis Locais
            string userSubMenuInput;

            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("Clothing Details:");

                if (input == "1")
                {
                    fod1.PrintFoodStats();
                }
                if (input == "2")
                {
                    fod2.PrintFoodStats();
                }
                if (input == "3")
                {
                    fod3.PrintFoodStats();
                }
                if (input == "4")
                {
                    fod4.PrintFoodStats();
                }
                if (input == "5")
                {
                    fod5.PrintFoodStats();
                }
                Console.WriteLine($"\n0. Go Back To Shop");

                userSubMenuInput = Console.ReadLine();

                if (userSubMenuInput != "0")
                {
                    Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                    PressAnyKeyToContinue();
                }
                else { ShowShopFood(input = ""); }
            }
        }

        public static void ShowShopCompanions(string input)
        {
            //Funcção para mostrar os items da loja de companheiros
            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("List of Companions: (Choose an option from 1 to 5)");
                Console.Write($"1. "); cmp1.PrintCompanionsInfo();
                Console.Write($"2. "); cmp2.PrintCompanionsInfo();
                Console.Write($"3. "); cmp3.PrintCompanionsInfo();
                Console.Write($"4. "); cmp4.PrintCompanionsInfo();
                Console.Write($"5. "); cmp5.PrintCompanionsInfo();
                Console.WriteLine($"\n0. Exit Shop");

                input = Console.ReadLine();

                //Switch para Mostrar Informação do Item selecionado
                switch (input)
                {
                    case "1":
                        CleanConsole();
                        ShowCompanionsStatistics(input);
                        break;
                    case "2":
                        CleanConsole();
                        ShowCompanionsStatistics(input);
                        break;
                    case "3":
                        CleanConsole();
                        ShowCompanionsStatistics(input);
                        break;
                    case "4":
                        CleanConsole();
                        ShowCompanionsStatistics(input);
                        break;
                    case "5":
                        CleanConsole();
                        ShowCompanionsStatistics(input);
                        break;
                    case "0":
                        Console.WriteLine("Go Back To Main Menu...");
                        WaitingTime(500);
                        OpenShop();
                        break;
                    default:
                        Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                        break;
                }
            }
            OpenShop();
        }

        public static void ShowCompanionsStatistics(string input)
        {
            //Funcção para mostrar os items da loja de armas
            //Variaveis Locais
            string userSubMenuInput;

            while (input != "0")
            {
                CleanConsole();
                Console.WriteLine("Companion Details:");

                if (input == "1")
                {
                    cmp1.PrintCompanionStats();
                }
                if (input == "2")
                {
                    cmp2.PrintCompanionStats();
                }
                if (input == "3")
                {
                    cmp3.PrintCompanionStats();
                }
                if (input == "4")
                {
                    cmp4.PrintCompanionStats();
                }
                if (input == "5")
                {
                    cmp5.PrintCompanionStats();
                }
                Console.WriteLine($"\n0. Go Back To Shop");

                userSubMenuInput = Console.ReadLine();

                if (userSubMenuInput != "0")
                {
                    Console.WriteLine($"Ohh im sry {PLAYER_NAME} but that is not even an option!");
                    PressAnyKeyToContinue();
                }
                else { ShowShopCompanions(input = ""); }
            }
        }

        public static void PressAnyKeyToContinue()
        {
            //Função para pausar o programa até que o utilizador pressione uma tecla
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        public static void CleanConsole()
        {
            //Função para limpar a consola
            Console.Clear();
        }

        public static void WaitingTime(int milliseconds)
        {
            //Função para simular tempo de espera
            System.Threading.Thread.Sleep(milliseconds);
        }       
    }
}