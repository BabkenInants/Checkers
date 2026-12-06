using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private AnimationsSettings animationsSettings;
    private Cell[,] _cells = new Cell[8, 8];
    private List<Piece> _blackPieces;
    private List<Piece> _whitePieces;
    private bool _isWhitesTurn = true;
    private Dictionary<Piece, List<Move>> _validMoves;
    private Cell _selectedCell;
    private List<Piece> _piecesCapturedDuringMove = new();
    private const int MaxQuietPlies = 30;
    private const int RepetitionLimit = 3;
    private int _quietPlies;
    private bool _gameOver;
    private readonly Dictionary<string, int> _positionCounts = new();

    #region Events

    //Subscribing
    private void OnEnable()
    {
        Events.OnCellPointerDown += HandleOnCellPointerDown;
        Events.OnWhiteCellPointerDown += HandleOnWhiteCellPointerDown;
        Events.OnPiecesInitialized += HandleOnPiecesInitialized;
        Events.OnCellsInitialized += HandleOnCellsInitialized;
    }

    //Unsubscribing
    private void OnDisable()
    {
        Events.OnCellPointerDown -= HandleOnCellPointerDown;
        Events.OnWhiteCellPointerDown -= HandleOnWhiteCellPointerDown;
        Events.OnPiecesInitialized -= HandleOnPiecesInitialized;
        Events.OnCellsInitialized -= HandleOnCellsInitialized;
    }
    
    private void HandleOnCellPointerDown(Cell cell)
    {
        if (_gameOver || Piece.MovingCount > 0) return;
        //Selecting a cell with piece
        if (cell.piece != null && _validMoves.ContainsKey(cell.piece))
        {
            _selectedCell = cell;
            Events.RaiseOnCellSelected(cell);
        }
        //Making a move
        else if (cell.piece == null && _selectedCell != null)
        {
            var move = _validMoves[_selectedCell.piece]?.FirstOrDefault(m => m.LandPos == cell.position);
            if(move != null)
                MakeMove(cell.position, move);
            else DeselectCell();
        }
        //Deselecting cell
        else if (_selectedCell != null) DeselectCell();
    }

    private void DeselectCell()
    {
        if (_piecesCapturedDuringMove.Count > 0) return;
        _selectedCell = null;
        Events.RaiseOnCellDeselected();
    }

    private void HandleOnWhiteCellPointerDown()
    {
        if (_selectedCell != null) DeselectCell();
    }

    private void HandleOnPiecesInitialized(List<Piece> blackPieces, List<Piece> whitePieces)
    {
        _blackPieces = new List<Piece>(blackPieces);
        _whitePieces = new List<Piece>(whitePieces);
        FindPiecesThatCanMove();
    }
    
    private void HandleOnCellsInitialized(Cell[,] cells) =>
        _cells = cells;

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
            List<Move> captureMoves = FindCaptureMoves(piece);
            if (captureMoves.Count > 0) foundCaptureMove = true;
            List<Move> moves = foundCaptureMove ? captureMoves : FindSimpleMoves(piece);
            if(moves.Count > 0) _validMoves.Add(piece, moves);
        }
        
        //filtering for only capture moves if at least one was found
        if (foundCaptureMove)
            _validMoves = _validMoves.Where(o => o.Value.Any(m => m.IsCaptureMove))
                .ToDictionary(o => o.Key, o => o.Value);
        
        CheckGameOver();
    }

    private void CheckGameOver()
    {
        if(_validMoves.Count > 0)
            Events.RaiseOnValidMovesFound(_validMoves);
        else EndGame();
    }

    private void EndGame()
    {
        _gameOver = true;
        Events.RaiseOnGameOver();
        Debug.Log(_isWhitesTurn ? "Blacks won" : "Whites won");
    }
    
    private List<Move> FindCaptureMoves(Piece piece) =>
        piece.isQueen? FindCaptureMovesForQueen(piece) : FindCaptureMovesForMen(piece);

    private List<Move> FindSimpleMoves(Piece piece) =>
        piece.isQueen ? FindSimpleMovesForQueen(piece) : FindSimpleMovesForMen(piece);
    
    private List<Move> FindSimpleMovesForMen(Piece piece)
    {
        //choosing possible directions based on piece color
        var rowDir = piece.color == Piece.Color.Black ? 1 : -1;
        GridPos[] directions = { new(rowDir, 1), new(rowDir, -1) };
        
        var moves = new List<Move>();
        foreach (GridPos direction in directions)
        {
            var tempPos = piece.position + direction;
            if (tempPos.IsValid() && _cells[tempPos.row, tempPos.column].IsEmpty) 
                moves.Add(new Move(piece.position, tempPos, null));
        }
        return moves;
    }

    private List<Move> FindCaptureMovesForMen(Piece piece)
    {
        GridPos[] directions = { new(1, 1), new(1, -1), new(-1, 1), new(-1, -1) };
        var moves = new List<Move>();
        foreach (GridPos direction in directions)
        {
            GridPos enemyPos = piece.position + direction;
            GridPos landPos = piece.position + direction * 2;
            if (!landPos.IsValid()) continue;
            Piece enemy = _cells[enemyPos.row, enemyPos.column].piece;
            if(enemy == null || enemy.color == piece.color || enemy.isCaptured) continue;
            if(!_cells[landPos.row, landPos.column].IsEmpty) continue;
            moves.Add(new Move(piece.position, landPos, enemy));
        }
        return moves;
    }

    private List<Move> FindSimpleMovesForQueen(Piece piece)
    {
        var moves = new List<Move>();
        GridPos[] directions = { new(1, 1), new(1, -1), new(-1, -1), new(-1, 1) };

        foreach (GridPos direction in directions)
        {
            for (var delta = 1; delta <= 7; delta++)
            {
                GridPos tempPos = piece.position + direction * delta;
                if (!tempPos.IsValid()) break;
                if (_cells[tempPos.row, tempPos.column].IsEmpty) 
                    moves.Add(new Move(piece.position, tempPos, null));
                else break;
            }
        }

        return moves;
    }

    private List<Move> FindCaptureMovesForQueen(Piece piece)
    {
        var moves = new List<Move>();
        GridPos[] directions = { new(1, 1), new(1, -1), new(-1, -1), new(-1, 1) };

        foreach (GridPos direction in directions)
        {
            for (var delta = 1; delta <= 7; delta++)
            {
                GridPos tempPos = piece.position + direction * delta;
                if (!tempPos.IsValid()) break;
                var cell = _cells[tempPos.row, tempPos.column];
                if (cell.IsEmpty || cell.piece == piece)
                    continue;

                var enemy = cell.piece;
                if (enemy.color == piece.color || enemy.isCaptured) break;
                var landPos = tempPos + direction;
                var landings = new List<Move>();
                var withContinuation = new List<Move>();
                
                while (landPos.IsValid())
                {
                    var landCell = _cells[landPos.row, landPos.column];
                    if (!landCell.IsEmpty && landCell.piece != piece) break;
                    var startPos = piece.position;
                    piece.position = landPos;
                    enemy.isCaptured = true;
                    bool canContinue = FindCaptureMovesForQueen(piece).Count > 0;
                    (canContinue? withContinuation : landings).Add(new Move(startPos, landPos, enemy));
                    piece.position = startPos;
                    enemy.isCaptured = false;
                    landPos += direction;
                }
                
                moves.AddRange(withContinuation.Count > 0 ? withContinuation : landings);
                break;
            }
        }

        return moves;
    }

    #endregion

    #region Making Move
    
    private void MakeMove(GridPos landPos, Move move)
    {
        var piece = _selectedCell.piece;
        var wasQueen = piece.isQueen;
        var newCell = _cells[landPos.row, landPos.column];
        piece.MovePiece(_selectedCell, newCell);
        
        //capturing piece if we have one to capture
        if (move.CapturedPiece != null)
        {
            move.CapturedPiece.BecomeCaptured();
            _piecesCapturedDuringMove.Add(move.CapturedPiece);
        }
        
        var captureMoves = move.IsCaptureMove? FindCaptureMoves(piece) : null;
        //showing next possible moves from land position if possible
        if (captureMoves?.Count > 0)
        {
            _selectedCell = newCell;
            _validMoves.Clear();
            _validMoves.Add(piece, captureMoves);
            Events.RaiseOnValidMovesFound(_validMoves);
            Events.RaiseOnCellSelected(newCell);
        }
        //ending the move
        else
        {
            _selectedCell = null;
            var madeProgress = !wasQueen || _piecesCapturedDuringMove.Count > 0;
            _isWhitesTurn = !_isWhitesTurn;
            RemoveCapturedPieces();
            Events.RaiseOnTurnChanged(_isWhitesTurn);
            FindPiecesThatCanMove();
            if (!_gameOver) UpdateDrawState(madeProgress);
        }
        Events.RaiseOnMoveMade(move, captureMoves?.Count > 0);
    } 
    
    private void RemoveCapturedPieces()
    {
        foreach (var p in _piecesCapturedDuringMove)
        {
            _cells[p.position.row, p.position.column].piece = null;
            (p.color == Piece.Color.Black ? _blackPieces : _whitePieces).Remove(p);
            p.Delete();
        }
        _piecesCapturedDuringMove.Clear();
    }
    
    #endregion

    #region Draw

    private string GetPositionKey()
    {
        var sb = new StringBuilder(65);
        for (var row = 0; row < 8; row++)
            for (var col = 0; col < 8; col++)
            {
                var cell = _cells[row, col];
                if (cell == null) continue;
                var p = cell.piece;
                sb.Append(p == null ? '.'
                    : p.color == Piece.Color.White ? (p.isQueen ? 'W' : 'w')
                    : (p.isQueen ? 'B' : 'b'));
            }
        sb.Append(_isWhitesTurn ? 'w' : 'b');
        return sb.ToString();
    }

    private void UpdateDrawState(bool madeProgress)
    {
        // a capture or a man move is irreversible, so no earlier position can repeat
        if (madeProgress)
        {
            _quietPlies = 0;
            _positionCounts.Clear();
        }
        else _quietPlies++;

        var key = GetPositionKey();
        _positionCounts[key] = _positionCounts.GetValueOrDefault(key) + 1;

        if (_positionCounts[key] >= RepetitionLimit) EndInDraw("Threefold repetition");
        else if (_quietPlies >= MaxQuietPlies) EndInDraw("No progress");
    }

    public void EndInDraw(string reason)
    {
        if (_gameOver) return;
        _gameOver = true;
        Events.RaiseOnGameOver();
        Events.RaiseOnDraw(reason);
        Debug.Log("Draw");
    }

    #endregion
}

public class Move
{
    public GridPos StartPos;
    public GridPos LandPos;
    public Piece CapturedPiece;
    public bool IsCaptureMove => CapturedPiece != null;

    public Move(GridPos startPos, GridPos landPos, Piece capturedPiece)
    {
        StartPos = startPos;
        LandPos = landPos;
        CapturedPiece = capturedPiece;
    }
}