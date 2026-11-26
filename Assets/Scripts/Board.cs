using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private GameObject whiteCellPrefab;
    [SerializeField] private GameObject blackCellPrefab;
    [SerializeField] private GameObject whitePiecePrefab;
    [SerializeField] private GameObject blackPiecePrefab;
    [SerializeField] private Transform firstCell;
    [SerializeField] private Color cellWithMoveColor;
    private Cell[,] _cells = new Cell[8, 8];
    private List<Piece> _blackPieces = new ();
    private List<Piece> _whitePieces = new ();
    private bool _isWhitesTurn = true;
    private const int BoardCols = 8;
    private const int BoardRows = 8;
    private const float CellSize = 1f;
    private Dictionary<Piece, List<Move>> _validMoves;
    private Cell _selectedCell;
    
    private void Start() => GenerateBoard();

    #region Board And Pieces Generation
    
    /// Generates the board cells, and links them respectively to _cells matrix
    private void GenerateBoard()
    {
        var isWhite = false;
        for (var row = 0; row < BoardRows; row++)
        {
            for (var col = 0; col < BoardCols; col++)
            {
                isWhite = !isWhite;
                if (row == 0 && col == 0) continue;
                var deltaPos = new Vector3(col * CellSize, -row * CellSize, 0);
                GameObject cellGo = Instantiate(isWhite ? whiteCellPrefab : blackCellPrefab, firstCell.position + deltaPos,
                    Quaternion.identity, transform);
                if (!isWhite)
                {
                    var cell = cellGo.GetComponent<Cell>();
                    cell.position = new GridPos(row, col);
                    _cells[row, col] = cell;
                }
            }
            isWhite = !isWhite;
        }
        Events.RaiseOnCellsInitialized(_cells);
        // InstantiateDefaultPieces();
        InstantiateTestPosition();
    }
    
    /// Instantiating pieces in starting positions
    private void InstantiateDefaultPieces()
    {
        //Instantiating black pieces
        for (var row = 0; row < 3; row++)
            for (var col = 0; col < BoardCols; col++)
                InstantiatePiece(row, col, Piece.Color.Black);
        
        //Instantiating white pieces
        for (var row = 5; row < BoardRows; row++)
            for (var col = 0; col < BoardCols; col++)
                InstantiatePiece(row, col, Piece.Color.White);
        
        FindPiecesThatCanMove();
    }
    
    private void InstantiatePiece(int row, int col, Piece.Color color)
    {
        if (_cells[row, col] != null && _cells[row, col].piece == null)
        {
            GameObject prefab = color == Piece.Color.Black ? blackPiecePrefab : whitePiecePrefab;
            var piece = Instantiate(prefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
            piece.position = new GridPos(row, col);
            _cells[row, col].piece = piece;
            (color == Piece.Color.Black? _blackPieces : _whitePieces).Add(piece);
        }
    }
    
    //DebugPosition
    private void InstantiateTestPosition()
    {
        InstantiatePiece(4, 3, Piece.Color.Black);
        InstantiatePiece(4, 5, Piece.Color.Black);
        InstantiatePiece(2, 5, Piece.Color.Black);
        InstantiatePiece(2, 3, Piece.Color.Black);
        
        //Instantiating white pieces
        for (var row = 5; row < BoardRows; row++)
            for (var col = 0; col < BoardCols; col++)
                InstantiatePiece(row, col, Piece.Color.White);
        
        FindPiecesThatCanMove();
    }

    #endregion

    #region Finding Valid Moves
    
    private void FindPiecesThatCanMove()
    {
        _validMoves?.Clear();
        _validMoves = new Dictionary<Piece, List<Move>>();
        var foundCaptureMove = false;
        
        // Find capture or simple moves for the current player's pieces
        foreach (Piece piece in _isWhitesTurn ? _whitePieces : _blackPieces)
        {
            List<Move> captureMoves = FindCaptureMoves(piece, piece.position, piece.position, 
                new List<Piece>(), new List<GridPos>(), new List<Move>());
            if (captureMoves.Count > 0) foundCaptureMove = true;
            List<Move> moves = foundCaptureMove? captureMoves : FindSimpleMoves(piece);
            Debug.Log(moves); 
            if(moves.Count > 0) _validMoves.Add(piece, moves);
        }
        
        //filtering for only capture moves if at least one was found
        if (foundCaptureMove)
            _validMoves = _validMoves.Where(o => o.Value.Any(m => m.IsCaptureMove))
                .ToDictionary(o => o.Key, o => o.Value);
        
        //Debug
        foreach (var key in _validMoves.Keys)
        {
            foreach (Move move in _validMoves[key])
                Debug.Log($"piece:{key.position}, move:{move.Path[^1]}, {move.IsCaptureMove}");
        }
        Events.RaiseOnValidMovesFound(_validMoves);
    }

    //Returns simple non-capture moves for a piece
    private List<Move> FindSimpleMoves(Piece piece)
    {
        //choosing possible directions based on piece color
        var rowDir = piece.color == Piece.Color.Black ? 1 : -1;
        GridPos[] directions = { new(rowDir, 1), new(rowDir, -1) };
        
        var moves = new List<Move>();
        foreach (GridPos direction in directions)
        {
            var tempPos = piece.position + direction;
            if (piece.isQueen)
                while (tempPos.IsValid() && _cells[tempPos.row, tempPos.column].IsEmpty)
                {
                    moves.Add(new Move(new List<GridPos> { tempPos }, null));
                    tempPos += direction;
                }
            else if (tempPos.IsValid() && _cells[tempPos.row, tempPos.column].IsEmpty)
                moves.Add(new Move(new List<GridPos> { tempPos }, null));
        }
        return moves;
    }

    private List<Move> FindCaptureMoves(Piece piece, GridPos pos, GridPos startPos, List<Piece> captured,
        List<GridPos> path, List<Move> result)
    {
        var found = false;
        GridPos[] directions = { new(1, 1), new(1, -1), new(-1, 1), new(-1, -1) };
        foreach (GridPos direction in directions)
        {
            GridPos enemyPos = pos + direction;
            GridPos landPos = pos + direction * 2;
            if (!landPos.IsValid()) continue;
            Piece enemy = _cells[enemyPos.row, enemyPos.column].piece;
            if(enemy == null || enemy.color == piece.color || captured.Contains(enemy)) continue;
            if (_cells[landPos.row, landPos.column].piece != null && landPos != startPos) continue;
            found = true;
            captured.Add(enemy);
            path.Add(landPos);
            FindCaptureMoves(piece, landPos, startPos, captured, path, result);
            path.RemoveAt(path.Count - 1);
            captured.Remove(enemy);
        }
        if (!found && path.Count > 0)
            result.Add(new Move(new List<GridPos>(path), new List<Piece>(captured)));
        return result;
    }

    #endregion

    #region Events

    private void OnEnable()
    {
        Events.OnMoveMade += HandleOnMoveMade;
        Events.OnCellPointerDown += HandleOnCellPointerDown;
    }

    private void OnDisable()
    {
        Events.OnMoveMade -= HandleOnMoveMade;
        Events.OnCellPointerDown -= HandleOnCellPointerDown;
    }

    private void HandleOnMoveMade()
    {
        _isWhitesTurn = !_isWhitesTurn;
        FindPiecesThatCanMove();
    }
    
    private void HandleOnCellPointerDown(Cell cell)
    {
        //Selecting a cell with piece
        if (cell.piece != null && _validMoves.ContainsKey(cell.piece))
        {
            _selectedCell = cell;
            Events.RaiseOnCellSelected(cell);
        }
        //Making a move
        else if (cell.piece == null && _selectedCell != null && _validMoves[_selectedCell.piece].Any(m => m.Path[0] == cell.position))
        {
            Debug.Log("move");
        }
        //Deselecting cell
        else 
        {
            _selectedCell = null;
            Events.RaiseOnCellDeselected();
        }
    }

    #endregion
}

public class Move
{
    public List<GridPos> Path;
    public List<Piece> CapturedPieces;
    public bool IsCaptureMove => CapturedPieces?.Count > 0;

    public Move(List<GridPos> path, List<Piece> capturedPieces)
    {
        Path = path;
        CapturedPieces = capturedPieces;
    }
}