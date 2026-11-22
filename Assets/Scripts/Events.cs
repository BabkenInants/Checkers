using System;
using System.Collections.Generic;

public static class Events
{
    public static event Action<Piece> OnCellPointerDown;
    public static event Action<Dictionary<Piece, List<Move>>> OnValidMovesFound;
    public static event Action<Cell[,]> OnCellsInitialized;
    
    public static void RaiseOnCellPointerDown(Piece piece) => OnCellPointerDown?.Invoke(piece);
    
    public static void RaiseOnValidMovesFound(Dictionary<Piece, List<Move>> moves) =>  OnValidMovesFound?.Invoke(moves);
    
    public static void RaiseOnCellsInitialized(Cell[,] cells) => OnCellsInitialized?.Invoke(cells);
}