using System.ComponentModel;
using Exiled.API.Interfaces;

namespace WelcomePlugin
{
    public class Config : IConfig
    {
        [Description("Activer ou désactiver le plugin")]
        public bool IsEnabled { get; set; } = true;

        [Description("Afficher les messages de debug")]
        public bool Debug { get; set; } = false;

        [Description("Message de bienvenue à afficher")]
        public string WelcomeMessage { get; set; } = "<color=yellow>Bienvenue sur notre serveur ! Bon jeu et respecte les règles.</color>";

        [Description("Durée d'affichage du message (en secondes)")]
        public ushort Duration { get; set; } = 10;
    }
}
