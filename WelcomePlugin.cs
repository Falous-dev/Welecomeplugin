using System;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using PlayerEvents = Exiled.Events.Handlers.Player;

namespace WelcomePlugin
{
    public class WelcomePlugin : Plugin<Config>
    {
        public override string Name => "Welcome Plugin";
        public override string Author => "Falous-Dev";
        public override Version Version => new Version(1, 0, 0);

        public override void OnEnabled()
        {
            PlayerEvents.Verified += OnPlayerVerified;
            Log.Info("Welcome Plugin chargé avec succès!");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            PlayerEvents.Verified -= OnPlayerVerified;
            Log.Info("Welcome Plugin désactivé!");
            base.OnDisabled();
        }

        private void OnPlayerVerified(VerifiedEventArgs ev)
        {
            // Envoyer un broadcast privé au joueur qui vient de rejoindre
            ev.Player.Broadcast(Config.Duration, Config.WelcomeMessage, shouldClearPrevious: true);
            
            Log.Info($"Message de bienvenue envoyé à {ev.Player.Nickname}");
        }
    }
}
