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
    private Cell[,] _cells = new Cell[8, 8];
    private List<Piece> _blackPieces = new ();
    private List<Piece> _whitePieces = new ();
    private bool _isWhitesTurn = true;
    private const int BoardCols = 8;
    private const int BoardRows = 8;
    private const float CellSize = 1f;
    private Dictionary<Piece, List<Move>> _validMoves;
    private Cell _selectedCell;
    private List<Piece> _piecesCapturedDuringMove = new();
    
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
        InstantiateDefaultPieces();
        // InstantiateTestPosition();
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
    
    private void InstantiatePiece(int row, int col, Piece.Color color, bool isQueen = false)
    {
        if (_cells[row, col] != null && _cells[row, col].piece == null)
        {
            GameObject prefab = color == Piece.Color.Black ? blackPiecePrefab : whitePiecePrefab;
            var piece = Instantiate(prefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
            piece.position = new GridPos(row, col);
            if(isQueen) piece.Promote();
            _cells[row, col].piece = piece;
            (color == Piece.Color.Black? _blackPieces : _whitePieces).Add(piece);
        }
    }
    
    //DebugPosition
    private void InstantiateTestPosition()
    {
        InstantiatePiece(4, 3, Piece.Color.Black);
        InstantiatePiece(4, 5, Piece.Color.Black);
        // InstantiatePiece(2, 5, Piece.Color.Black);
        InstantiatePiece(2, 3, Piece.Color.Black);
        
        //Instantiating white pieces
        for (var row = 5; row < BoardRows; row++)
            for (var col = 0; col < BoardCols; col++)
                InstantiatePiece(row, col, Piece.Color.White, true);
        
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
            List<Move> captureMoves = FindCaptureMoves(piece);
            if (captureMoves.Count > 0) foundCaptureMove = true;
            List<Move> moves = foundCaptureMove ? captureMoves : FindSimpleMoves(piece);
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
                Debug.Log($"piece:{key.position}, move:{move.LandPos}, {move.IsCaptureMove}");
        }
        
        //checking if the game is over
        if(_validMoves.Count > 0)
            Events.RaiseOnValidMovesFound(_validMoves);
        else
            Debug.Log(_isWhitesTurn? "Blacks won" : "Whites won");
    }
    
    private List<Move> FindCaptureMoves(Piece piece) =>
        piece.isQueen? FindCaptureMovesForQueen(piece) : FindCaptureMovesForMen(piece);

    private List<Move> FindSimpleMoves(Piece piece) =>
        piece.isQueen ? FindSimpleMovesForQueen(piece) : FindSimpleMovesForMen(piece);
    
    //Returns simple non-capture moves for a piece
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
                moves.Add(new Move(tempPos, null));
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
            moves.Add(new Move(landPos, enemy));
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
                    moves.Add(new Move(tempPos, null));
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
                var landCell = _cells[landPos.row, landPos.column];
                
                while (landPos.IsValid() && (landCell.IsEmpty || landCell.piece == piece))
                {
                    var startPos = piece.position;
                    piece.position = landPos;
                    enemy.isCaptured = true;
                    bool canContinue = FindCaptureMovesForQueen(piece).Count > 0;
                    (canContinue? withContinuation : landings).Add(new Move(landPos, enemy));
                    landPos += direction;
                    piece.position = startPos;
                    enemy.isCaptured = false;
                }
                
                moves.AddRange(withContinuation.Count > 0 ? withContinuation : landings);
                break;
            }
        }

        return moves;
    }

    #endregion

    #region Events

    private void OnEnable()
    {
        Events.OnCellPointerDown += HandleOnCellPointerDown;
        Events.OnWhiteCellPointerDown += DeselectCell;
    }

    private void OnDisable()
    {
        Events.OnCellPointerDown -= HandleOnCellPointerDown;
        Events.OnWhiteCellPointerDown -= DeselectCell;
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
        else if (cell.piece == null && _selectedCell != null)
        {
            var move = _validMoves[_selectedCell.piece]?.FirstOrDefault(m => m.LandPos == cell.position);
            if(move != null)
                MakeMove(cell.position, move);
        }
        //Deselecting cell
        else if (_piecesCapturedDuringMove.Count == 0) DeselectCell();
    }

    private void DeselectCell()
    {
        _selectedCell = null;
        Events.RaiseOnCellDeselected();
    }

    #endregion

    private void MakeMove(GridPos landPos, Move move)
    {
        Debug.Log("move!");
        var piece = _selectedCell.piece;
        var newCell = _cells[landPos.row, landPos.column];
        piece.MovePiece(_selectedCell, newCell);
        if (move.CapturedPiece != null)
        {
            var color = move.CapturedPiece.GetComponent<SpriteRenderer>().color;
            color.a = .5f;
            move.CapturedPiece.GetComponent<SpriteRenderer>().color = color;
            move.CapturedPiece.isCaptured = true;
            _piecesCapturedDuringMove.Add(move.CapturedPiece);
        }
        var captureMoves = move.IsCaptureMove? FindCaptureMoves(piece) : null;
        if (captureMoves?.Count > 0)
        {
            _selectedCell = newCell;
            _validMoves.Clear();
            _validMoves.Add(piece, captureMoves);
            Events.RaiseOnValidMovesFound(_validMoves);
            Events.RaiseOnCellSelected(newCell);
        }
        else
        {
            _selectedCell = null;
            _isWhitesTurn = !_isWhitesTurn;
            foreach (var p in _piecesCapturedDuringMove)
            {
                _cells[p.position.row, p.position.column].piece = null;
                (p.color == Piece.Color.Black ? _blackPieces : _whitePieces).Remove(p);
                Destroy(p.gameObject);
            }
            _piecesCapturedDuringMove.Clear();
            FindPiecesThatCanMove();
        }
    } 
}

public class Move
{
    public GridPos LandPos;
    public Piece CapturedPiece;
    public bool IsCaptureMove => CapturedPiece != null;

    public Move(GridPos landPos, Piece capturedPiece)
    {
        LandPos = landPos;
        CapturedPiece = capturedPiece;
    }
}