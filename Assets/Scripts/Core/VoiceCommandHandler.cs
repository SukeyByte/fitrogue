using UnityEngine;

namespace FitRogue.Core
{
    public class VoiceCommandHandler : MonoBehaviour
    {
        private VoiceInputManager voiceInput;

        private void Awake()
        {
            voiceInput = FindObjectOfType<VoiceInputManager>();
            if (voiceInput != null)
            {
                voiceInput.OnVoiceCommand += HandleCommand;
            }
        }

        private void HandleCommand(VoiceCommand command)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            switch (gm.currentState)
            {
                case GameState.WaveRest:
                    HandleSelectionCommand(command);
                    break;

                case GameState.Playing:
                case GameState.Boss:
                    if (command == VoiceCommand.Ultimate)
                    {
                        Debug.Log("[VoiceCommand] Ultimate activated!");
                    }
                    break;
            }

            // Pause/Resume works in any state
            if (command == VoiceCommand.Pause && gm.currentState == GameState.Playing)
            {
                gm.SetState(GameState.Paused);
            }
            else if (command == VoiceCommand.Resume && gm.currentState == GameState.Paused)
            {
                gm.SetState(GameState.Playing);
            }
        }

        private void HandleSelectionCommand(VoiceCommand command)
        {
            switch (command)
            {
                case VoiceCommand.Select1:
                    Debug.Log("[VoiceCommand] Selected option 1");
                    break;
                case VoiceCommand.Select2:
                    Debug.Log("[VoiceCommand] Selected option 2");
                    break;
                case VoiceCommand.Select3:
                    Debug.Log("[VoiceCommand] Selected option 3");
                    break;
            }
        }
    }
}
