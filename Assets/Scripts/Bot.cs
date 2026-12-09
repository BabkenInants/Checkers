using System;
using System.Collections.Generic;
using UnityEngine;

public class Bot : MonoBehaviour
{
    [SerializeField] private BotSettings settings;
    private Cell[,] _cells;
    private BoardState _currentState;

    //positive - white, negative - black
    //1 - man, 2 - queen, 0 - empty
    private sbyte[,] CellsToMatrix()
    {
        var matrix = new sbyte[8, 8];
        for (var row = 0; row < 8; row++)
        {
            for (var col = 0; col < 8; col++)
            {
                if (_cells[row, col]?.piece == null)
                {
                    matrix[row, col] = 0;
                    continue;
                }
                int whiteOrBlack = _cells[row, col].piece.color == Piece.Color.White ? 1 : -1;
                int queenOrMan = _cells[row, col].piece.isQueen ? 2 : 1;
                matrix[row, col] = (sbyte)(queenOrMan * whiteOrBlack);
            }
        }
        return matrix;
    }

    private int Evaluate(BoardState state)
    {
        var whitesScore = 0;
        var blacksScore = 0;
        for (var row = 0; row < 8; row++)
        {
            for (var col = 0; col < 8; col++)
            {
                sbyte cell = state.Cells[row, col];
                if (cell == 0) continue;
                int value = Math.Abs(cell) == 1 ? settings.ManValue : settings.QueenValue;
                if (Math.Abs(cell) == 1)
                {
                    int rowFromStart = cell > 0 ? row + 1 : 8 - row;
                    value += settings.RowMultiplier * rowFromStart;
                }
                if (cell > 0) whitesScore += value;
                else blacksScore += value;
            }
        }
        return state.IsWhitesTurn ? whitesScore - blacksScore : blacksScore - whitesScore;
    }

    private void GenerateMoves()
    {
        
    }

    private void NegaMaxScore()
    {
        
    }

    private void ApplyFullMoveOnBoard(BoardState state, Move move)
    {
        //moving the piece
        //removing captured piece if it's a capture move
        //promoting if needed
    }

    #region Events
    
    private void OnEnable()
    {
        Events.OnCellsInitialized += HandleOnCellsInitialized;
        Events.OnPiecesInitialized += HandleOnPiecesInitialized;
        Events.OnMoveMade += HandleOnMoveMade;
        Events.OnTurnChanged += HandleOnTurnChanged;
    }

    private void OnDisable()
    {
        Events.OnCellsInitialized -= HandleOnCellsInitialized;
        Events.OnPiecesInitialized -= HandleOnPiecesInitialized;
        Events.OnMoveMade -= HandleOnMoveMade;
        Events.OnTurnChanged -= HandleOnTurnChanged;
    }
    
    private void HandleOnCellsInitialized(Cell[,] cells) => _cells = cells;

    private void HandleOnPiecesInitialized(List<Piece> blackPieces, List<Piece> whitePieces) =>
        _currentState = new BoardState(CellsToMatrix(), true);

    private void HandleOnMoveMade(Move move, bool keepPreviews)
    {
        //moving the piece
        _currentState.Cells[move.LandPos.row, move.LandPos.column] = 
            _currentState.Cells[move.StartPos.row, move.StartPos.column];
        _currentState.Cells[move.StartPos.row, move.StartPos.column] = 0;
        //removing captured piece if it's a capture move
        if (move.IsCaptureMove)
            _currentState.Cells[move.CapturedPiece.position.row, move.CapturedPiece.position.column] = 0;
        //promoting if needed
        var piece = _currentState.Cells[move.LandPos.row, move.LandPos.column];
        var row = move.LandPos.row;
        if ((row == 0 && piece == -1) || (row == 7 && piece == 1))
            _currentState.Cells[move.LandPos.row, move.LandPos.column] *= 2;
    }

    private void HandleOnTurnChanged(bool isWhitesTurn)
    {
        _currentState.IsWhitesTurn = isWhitesTurn;
    }

    #endregion
}

public class BoardState
{
    public sbyte[,] Cells;
    public bool IsWhitesTurn;
    
    public BoardState(sbyte[,] cells, bool isWhitesTurn)
    {
        Cells = cells;
        IsWhitesTurn = isWhitesTurn;
    }

    public BoardState(BoardState copy)
    {
        Cells = copy.Cells.Clone() as sbyte[,];
        IsWhitesTurn = copy.IsWhitesTurn;
    }
}