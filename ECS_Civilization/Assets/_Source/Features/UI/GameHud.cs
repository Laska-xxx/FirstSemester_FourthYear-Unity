using System;
using Features.Builders.Data;
using Features.Cities.Data;
using Features.Map.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.UI
{
    public class GameHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text turnText;
        [SerializeField] private TMP_Text foodText;
        [SerializeField] private TMP_Text productionText;
        [SerializeField] private TMP_Text movementText;
        [SerializeField] private TMP_Text chargesText;
        [SerializeField] private TMP_Text tileInfoText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text improveButtonText;
        [SerializeField] private Button improveButton;
        [SerializeField] private Button endTurnButton;
        [SerializeField] private GameObject completionPanel;
        [SerializeField] private Button restartButton;

        public event Action ImprovementRequested;
        public event Action EndTurnRequested;
        public event Action RestartRequested;

        private void OnEnable()
        {
            improveButton.onClick.AddListener(RequestImprovement);
            endTurnButton.onClick.AddListener(RequestEndTurn);
            restartButton.onClick.AddListener(RequestRestart);
        }

        private void OnDisable()
        {
            improveButton.onClick.RemoveListener(RequestImprovement);
            endTurnButton.onClick.RemoveListener(RequestEndTurn);
            restartButton.onClick.RemoveListener(RequestRestart);
        }

        public void Render(int turn, in City city, in Builder builder, ImprovementType availableImprovement)
        {
            turnText.text = $"Ход {turn}";
            foodText.text = $"{city.Stockpile.x} (+{city.IncomePerTurn.x})";
            productionText.text = $"{city.Stockpile.y} (+{city.IncomePerTurn.y})";
            movementText.text = $"{builder.MovementPoints}/{builder.MaxMovementPoints}";
            chargesText.text = $"{builder.Charges}/{builder.MaxCharges}";
            improveButtonText.text = availableImprovement switch
            {
                ImprovementType.Farm => "Построить ферму",
                ImprovementType.Mine => "Построить шахту",
                _ => "Улучшить клетку"
            };
            improveButton.interactable = !city.IsComplete && availableImprovement != ImprovementType.None && builder.Charges > 0;
            endTurnButton.interactable = !city.IsComplete;
            statusText.text = city.IsComplete ? "Все клетки поселения улучшены." : GetStatus(builder, availableImprovement);
            completionPanel.SetActive(city.IsComplete);
        }

        public void ShowTile(in Tile tile, Vector2Int income)
        {
            string name = tile.IsCityCenter ? "Поселение" : tile.Terrain switch
            {
                TerrainType.Plains => "Равнина",
                TerrainType.Hills => "Горы",
                TerrainType.Forest => "Лес",
                TerrainType.Water => "Вода",
                _ => string.Empty
            };

            if (tile.Improvement == ImprovementType.Farm)
                name += " · ферма";
            if (tile.Improvement == ImprovementType.Mine)
                name += " · шахта";

            string details = tile.IsWorked ? $"Еда +{income.x}   Производство +{income.y}" : "За пределами поселения";
            tileInfoText.text = $"{name}\n{details}";
        }

        private static string GetStatus(in Builder builder, ImprovementType availableImprovement)
        {
            return builder.ActionResult switch
            {
                BuilderActionResult.OutOfRange => "Выбери клетку с общей стороной.",
                BuilderActionResult.NoMovement => "Очки движения закончились.",
                BuilderActionResult.Blocked => "Строитель не может войти в воду.",
                BuilderActionResult.FarmBuilt => builder.Charges == 0 ? "Ферма готова. Новый ход вернёт заряд." : "Ферма построена. Доход еды вырос.",
                BuilderActionResult.MineBuilt => builder.Charges == 0 ? "Шахта готова. Новый ход вернёт заряд." : "Шахта построена. Производство выросло.",
                BuilderActionResult.NoCharges => "Новый ход восстановит один заряд.",
                BuilderActionResult.AlreadyImproved => "Клетка уже улучшена.",
                BuilderActionResult.InvalidTerrain => "Здесь нельзя построить улучшение.",
                _ when builder.Charges == 0 => "Новый ход восстановит один заряд.",
                _ when availableImprovement == ImprovementType.None => "Строй на свободных клетках поселения.",
                _ => "Кликни по соседней клетке для движения."
            };
        }

        private void RequestImprovement() => ImprovementRequested?.Invoke();
        private void RequestEndTurn() => EndTurnRequested?.Invoke();
        private void RequestRestart() => RestartRequested?.Invoke();
    }
}
