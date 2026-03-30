using System.Collections.Generic;
using UnityEngine;
using FitRogue.Player;
using FitRogue.UI;

namespace FitRogue.Roguelike
{
    public class CardSelectionManager : MonoBehaviour
    {
        public System.Action OnSelectionComplete;

        private RewardOption currentReward;
        private SkillPool currentPool;
        private List<SkillInstance> playerSkills;
        private SkillSelectPanel selectPanel;

        public void ShowSelection(SkillPool pool, List<SkillInstance> skills, int waveIndex)
        {
            currentPool = pool;
            playerSkills = skills;

            var generator = new RewardGenerator();
            currentReward = generator.Generate(pool, skills, waveIndex);

            // Show visual panel
            if (selectPanel == null)
                selectPanel = FindObjectOfType<SkillSelectPanel>();
            if (selectPanel != null)
                selectPanel.Show(currentReward);

            Debug.Log("[CardSelection] Selection available. Press 1-3 for new skills, 4-6 for upgrades.");
        }

        private void Update()
        {
            if (currentReward == null) return;

            // 键盘选择占位
            if (Input.GetKeyDown(KeyCode.Alpha1) && currentReward.newSkillChoices.Count > 0)
                SelectNewSkill(0);
            else if (Input.GetKeyDown(KeyCode.Alpha2) && currentReward.newSkillChoices.Count > 1)
                SelectNewSkill(1);
            else if (Input.GetKeyDown(KeyCode.Alpha3) && currentReward.newSkillChoices.Count > 2)
                SelectNewSkill(2);
            else if (Input.GetKeyDown(KeyCode.Alpha4) && currentReward.upgradeOptions.Count > 0)
                SelectUpgrade(0);
            else if (Input.GetKeyDown(KeyCode.Alpha5) && currentReward.upgradeOptions.Count > 1)
                SelectUpgrade(1);
            else if (Input.GetKeyDown(KeyCode.Alpha6) && currentReward.upgradeOptions.Count > 2)
                SelectUpgrade(2);
        }

        private void SelectNewSkill(int index)
        {
            var skill = currentReward.newSkillChoices[index];
            playerSkills.Add(new SkillInstance
            {
                skillId = skill.id,
                level = 1
            });
            Debug.Log($"[CardSelection] Learned new skill: {skill.name}");
            CompleteSelection();
        }

        private void SelectUpgrade(int index)
        {
            var upgrade = currentReward.upgradeOptions[index];
            upgrade.skill.level++;
            Debug.Log($"[CardSelection] Upgraded {upgrade.skill.Definition.name} -> Lv{upgrade.skill.level}");
            CompleteSelection();
        }

        private void CompleteSelection()
        {
            currentReward = null;
            if (selectPanel != null)
                selectPanel.Hide();
            OnSelectionComplete?.Invoke();
        }
    }
}
