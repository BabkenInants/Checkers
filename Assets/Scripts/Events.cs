using System;
using System.Collections.Generic;

public static class Events
{
    public static event Action<Cell> OnCellPointerDown;
    public static event Action<Dictionary<Piece, List<Move>>> OnValidMovesFound;
    public static event Action<Cell[,]> OnCellsInitialized;
    public static event Action<List<Piece>, List<Piece>> OnPiecesInitialized;
    public static event Action<Cell> OnCellSelected;
    public static event Action OnCellDeselected;
    public static event Action OnWhiteCellPointerDown;
    public static event Action<string> OnGameOver;
    public static event Action<string> OnDraw;
    public static event Action<bool> OnTurnChanged;
    public static event Action<Move, bool> OnMoveMade;
    
    public static void RaiseOnCellPointerDown(Cell cell) => OnCellPointerDown?.Invoke(cell);
    public static void RaiseOnValidMovesFound(Dictionary<Piece, List<Move>> moves) =>  OnValidMovesFound?.Invoke(moves);
    public static void RaiseOnCellsInitialized(Cell[,] cells) => OnCellsInitialized?.Invoke(cells);
    public static void RaiseOnPiecesInitialized(List<Piece> blackPieces, List<Piece> whitePieces) => OnPiecesInitialized?.Invoke(blackPieces, whitePieces);
    public static void RaiseOnCellSelected(Cell cell) => OnCellSelected?.Invoke(cell);
    public static void RaiseOnCellDeselected() => OnCellDeselected?.Invoke();
    public static void RaiseOnWhiteCellPointerDown() => OnWhiteCellPointerDown?.Invoke();
    public static void RaiseOnGameOver(string message) => OnGameOver?.Invoke(message);
    public static void RaiseOnDraw(string reason) => OnDraw?.Invoke(reason);
    public static void RaiseOnTurnChanged(bool isWhitesTurn) => OnTurnChanged?.Invoke(isWhitesTurn);
    public static void RaiseOnMoveMade(Move move, bool keepPreviews) => OnMoveMade?.Invoke(move, keepPreviews);
}