using System;
using System.Collections.Generic;

public static class Events
{
    public static event Action<BlackCell> OnCellPointerDown;
    public static event Action<Dictionary<Piece, List<Move>>> OnValidMovesFound;
    public static event Action<BlackCell[,]> OnCellsInitialized;
    public static event Action<BlackCell> OnCellSelected;
    public static event Action OnCellDeselected;
    public static event Action OnWhiteCellPointerDown;
    public static event Action OnGameOver;
    public static event Action<bool> OnTurnChanged;
    public static event Action<Move, bool> OnMoveMade;
    
    public static void RaiseOnCellPointerDown(BlackCell blackCell) => OnCellPointerDown?.Invoke(blackCell);
    public static void RaiseOnValidMovesFound(Dictionary<Piece, List<Move>> moves) =>  OnValidMovesFound?.Invoke(moves);
    public static void RaiseOnCellsInitialized(BlackCell[,] cells) => OnCellsInitialized?.Invoke(cells);
    public static void RaiseOnCellSelected(BlackCell blackCell) => OnCellSelected?.Invoke(blackCell);
    public static void RaiseOnCellDeselected() => OnCellDeselected?.Invoke();
    public static void RaiseOnWhiteCellPointerDown() => OnWhiteCellPointerDown?.Invoke();
    public static void RaiseOnGameOver() => OnGameOver?.Invoke();
    public static void RaiseOnTurnChanged(bool isWhitesTurn) => OnTurnChanged?.Invoke(isWhitesTurn);
    public static void RaiseOnMoveMade(Move move, bool keepPreviews) => OnMoveMade?.Invoke(move, keepPreviews);
}