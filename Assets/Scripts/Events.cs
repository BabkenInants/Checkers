using System;
using System.Collections.Generic;
using UnityEngine;

public static class Events
{
    public static event Action<Cell> OnCellPointerDown;
    public static event Action<Dictionary<Piece, List<Move>>> OnValidMovesFound;
    public static event Action<Cell[,]> OnCellsInitialized;
    public static event Action OnMoveMade;
    public static event Action<Piece, GridPos> MovePiece;
    public static event Action<Cell> OnCellSelected;
    public static event Action OnCellDeselected;
    
    public static void RaiseOnCellPointerDown(Cell cell) => OnCellPointerDown?.Invoke(cell);
    
    public static void RaiseOnValidMovesFound(Dictionary<Piece, List<Move>> moves) =>  OnValidMovesFound?.Invoke(moves);
    
    public static void RaiseOnCellsInitialized(Cell[,] cells) => OnCellsInitialized?.Invoke(cells);
    
    public static void RaiseOnMoveMade() => OnMoveMade?.Invoke();
    public static void RaiseMovePiece(Piece piece, GridPos newPos) => MovePiece?.Invoke(piece, newPos);
    public static void RaiseOnCellSelected(Cell cell) => OnCellSelected?.Invoke(cell);
    public static void RaiseOnCellDeselected() => OnCellDeselected?.Invoke();
}