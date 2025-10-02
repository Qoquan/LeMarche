using System;


string[] fruits = new string[5]; // tableau avec max 5 fruits
int count = 0; // nombre de fruits actuellement dans le tableau
bool quitter = false;

while (!quitter)
{
    Console.WriteLine("\n=== MENU MARCHE DES FRUITS ==="); 
    Console.WriteLine("1. Ajouter un fruit"); 
    Console.WriteLine("2. Retirer un fruit"); 
    Console.WriteLine("3. Afficher les fruits"); 
    Console.WriteLine("4. Rechercher un fruit"); 
    Console.WriteLine("5. Quitter"); 
    Console.Write("Votre choix : ");
    
    string choix = Console.ReadLine();
    
    switch (choix) 
    { 
        case "1": // Ajouter
            if (count >= 5)
            { 
                Console.WriteLine("⚠️ Le panier est plein !");
            }
            else
            {
                Console.Write("Entrez le nom du fruit à ajouter : ");
                string fruit = Console.ReadLine();
                bool existe = false; 
                for (int i = 0; i < count; i++) 
                { 
                    if (fruits[i].Equals(fruit, StringComparison.OrdinalIgnoreCase)) 
                    { 
                        existe = true; 
                        break;
                    }
                }
                if (existe) {
                    Console.WriteLine("⚠️ Ce fruit existe déjà !");
                }
                else 
                { 
                    fruits[count] = fruit; 
                    count++; 
                    Console.WriteLine("✅ Fruit ajouté avec succès !");
                }
            } 
            break;

        case "2": // Retirer
            if (count == 0) 
            { 
                Console.WriteLine("⚠️ Le panier est vide !");
            }
            else 
            { 
                Console.Write("Entrez le nom du fruit à retirer : "); 
                string fruit = Console.ReadLine(); 
                int index = -1;
                
                for (int i = 0; i < count; i++)
                { 
                    if (fruits[i].Equals(fruit, StringComparison.OrdinalIgnoreCase)) 
                    { 
                        index = i; 
                        break;
                    }
                }
                
                if (index == -1) 
                { 
                    Console.WriteLine("⚠️ Ce fruit n'est pas dans le panier !");
                }
                else 
                { 
                    // Décaler les éléments pour "supprimer"
                    for (int i = index; i < count - 1; i++) 
                    { 
                        fruits[i] = fruits[i + 1];
                    } 
                    fruits[count - 1] = null; 
                    count--; 
                    Console.WriteLine("✅ Fruit retiré avec succès !");
                }
            } 
            break;

        case "3": 
            if (count == 0) 
            { 
                Console.WriteLine("⚠️ Le panier est vide !");
            }
            else 
            { 
                Console.WriteLine("📦 Fruits dans le panier :"); 
                for (int i = 0; i < count; i++) 
                { 
                    Console.WriteLine($"- {fruits[i]}");
                }
            } 
            break;

        case "4": // Rechercher
            if (count == 0)
            {
                Console.WriteLine("⚠️ Le panier est vide !");
            }
            else
            {
                Console.Write("Entrez le nom du fruit à rechercher : ");
                string fruit = Console.ReadLine();
                bool trouve = false;
                int index = -1; // <- déclaré ici

                for (int i = 0; i < count; i++)
                {
                    if (fruits[i].Equals(fruit, StringComparison.OrdinalIgnoreCase))
                    {
                        index = i;
                        trouve = true;
                        break;
                    }
                }

                if (trouve)
                {
                    Console.WriteLine($"✅ Ce fruit est bien dans le panier, en emplacement {index} !");
                }
                else
                {
                    Console.WriteLine("❌ Ce fruit n'est pas dans le panier.");
                }
            }
            break;

        case "5": // Quitter
            quitter = true;
            Console.WriteLine("👋 Merci d'avoir joué !");
            break;

        default:
            Console.WriteLine("⚠️ Choix invalide, réessayez !");
            break;
    }
}



