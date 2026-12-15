using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Bot : MonoBehaviour
{
    [SerializeField] private BotSettings settings;
    private Cell[,] _cells;
    private BoardState _currentState;
    public static bool IsMoving;

    private void Awake()
    {
        if(!LevelOptions.Instance.IsBotGame) Destroy(gameObject);
        else
        {
            settings = LevelOptions.Instance.CurrentBotSetting;
        }
    }

    private void OnDestroy() => IsMoving = false;

    #region Board Related Functions
    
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
                int value = Math.Abs(cell) == 1 ? settings.manValue : settings.queenValue;
                if (Math.Abs(cell) == 1)
                {
                    int rowFromStart = cell > 0 ? 8 - row : row + 1;
                    value += settings.rowMultiplier * rowFromStart;
                }
                if (cell > 0) whitesScore += value;
                else blacksScore += value;
            }
        }
        return state.IsWhitesTurn ? whitesScore - blacksScore : blacksScore - whitesScore;
    }

    private BoardState ApplyFullMoveOnBoard(BoardState state, FullMove move)
    {
        var newState = new BoardState(state);
        
        //moving the piece to the last landPos
        GridPos landPos = move.LandPositions[^1];
        sbyte piece = newState.Cells[move.StartPos.row, move.StartPos.column];
        newState.Cells[move.StartPos.row, move.StartPos.column] = 0;
        newState.Cells[landPos.row, landPos.column] = piece;
        
        //removing captured pieces if it's a capture move
        if (move.IsCaptureMove)
            foreach (GridPos piecePos in move.CapturedPieces)
                newState.Cells[piecePos.row, piecePos.column] = 0;
        
        //promoting if needed
        foreach (GridPos landP in move.LandPositions)
        {
            int row = landP.row;
            if ((row == 7 && piece == -1) || (row == 0 && piece == 1))
            {
                newState.Cells[landPos.row, landPos.column] *= 2;
                break;
            }
        }

        newState.IsWhitesTurn = !state.IsWhitesTurn;

        return newState;
    }

    #endregion
    
    #region Move Generation

    #region Simple Moves
    
    private List<FullMove> FindSimpleMoves(BoardState state, GridPos position, bool isWhite, bool isQueen) =>
        isQueen ? FindSimpleMovesForQueen(state, position) : FindSimpleMovesForMen(state, position, isWhite);
    
    private List<FullMove> FindSimpleMovesForMen(BoardState state, GridPos position, bool isWhite)
    {
        //choosing possible directions based on piece color
        var rowDir = isWhite ? -1 : 1;
        GridPos[] directions = { new(rowDir, 1), new(rowDir, -1) };
        
        var moves = new List<FullMove>();
        foreach (GridPos direction in directions)
        {
            var tempPos = position + direction;
            if (tempPos.IsValid() && state.Cells[tempPos.row, tempPos.column] == 0) 
                moves.Add(new FullMove(position, new List<GridPos> {tempPos}, null));
        }
        return moves;
    }
    
    private List<FullMove> FindSimpleMovesForQueen(BoardState state, GridPos position)
    {
        var moves = new List<FullMove>();
        GridPos[] directions = { new(1, 1), new(1, -1), new(-1, -1), new(-1, 1) };

        foreach (GridPos direction in directions)
        {
            for (var delta = 1; delta <= 7; delta++)
            {
                GridPos tempPos = position + direction * delta;
                if (!tempPos.IsValid()) break;
                if (state.Cells[tempPos.row, tempPos.column] == 0) 
                    moves.Add(new FullMove(position, new List<GridPos> {tempPos}, null));
                else break;
            }
        }

        return moves;
    }

    #endregion

    #region Capture Moves
    
    private static readonly GridPos[] Directions = { new(1, 1), new(1, -1), new(-1, -1), new(-1, 1) };

    private List<FullMove> FindCaptureMoves(BoardState state, GridPos startPos)
    {
        var results = new List<FullMove>();
        var board = new BoardState(state);
        sbyte piece = board.Cells[startPos.row, startPos.column];
        board.Cells[startPos.row, startPos.column] = 0;
        CaptureStep(board, startPos, startPos, piece, new List<GridPos>(), new List<GridPos>(), results);
        return results;
    }

    private void CaptureStep(BoardState board, GridPos startPos, GridPos current, sbyte piece,
        List<GridPos> lands, List<GridPos> captured, List<FullMove> results)
    {
        var captureMoves = GetCaptureMoves(board, current, piece, captured, true);

        if (captureMoves.Count == 0)
        {
            if (captured.Count > 0) //if we reached the end of the capture chain
                results.Add(new FullMove(startPos, new List<GridPos>(lands), new List<GridPos>(captured)));
            return;
        }

        foreach (var (enemy, land) in captureMoves)
        {
            lands.Add(land);
            captured.Add(enemy);
            CaptureStep(board, startPos, land, TryToPromote(piece, land), lands, captured, results);
            lands.RemoveAt(lands.Count - 1);
            captured.RemoveAt(captured.Count - 1);
        }
    }

    private sbyte TryToPromote(sbyte piece, GridPos pos) =>
        (piece == 1 && pos.row == 0) || (piece == -1 && pos.row == 7) ? (sbyte)(piece * 2) : piece;

    private List<(GridPos enemy, GridPos land)> GetCaptureMoves(BoardState board, GridPos startPos, 
        sbyte piece, List<GridPos> captured, bool filterQueenLandings)
    {
        var captureMoves = new List<(GridPos enemy, GridPos land)>();
        bool isQueen = Math.Abs(piece) == 2;

        foreach (GridPos dir in Directions)
        {
            GridPos enemyPos = startPos + dir;
            if (isQueen)
                while (enemyPos.IsValid() && board.Cells[enemyPos.row, enemyPos.column] == 0)
                    enemyPos += dir;

            if (!enemyPos.IsValid()) continue;
            sbyte enemy = board.Cells[enemyPos.row, enemyPos.column];
            if (enemy == 0 || enemy * piece > 0 || captured.Contains(enemyPos)) continue;

            var landings = new List<GridPos>();
            GridPos land = enemyPos + dir;
            while (land.IsValid() && board.Cells[land.row, land.column] == 0)
            {
                landings.Add(land);
                if (!isQueen) break;
                land += dir;
            }

            if (landings.Count == 0) continue;

            if (isQueen && filterQueenLandings)
            {
                captured.Add(enemyPos);
                var continuing = landings.FindAll(p => GetCaptureMoves(board, p, piece, captured, false).Count > 0);
                captured.RemoveAt(captured.Count - 1);
                if (continuing.Count > 0) landings = continuing;
            }

            foreach (GridPos pos in landings)
                captureMoves.Add((enemyPos, pos));
        }

        return captureMoves;
    }

    #endregion
    
    private List<FullMove> GenerateMoves(BoardState state)
    {
        var result = new List<FullMove>();
        var piecePositions = new List<GridPos>();
        for (var row = 0; row < 8; row++)
        for (var col = 0; col < 8; col++)
        {
            if (state.Cells[row, col] == 0) continue;
            if ((state.IsWhitesTurn && state.Cells[row, col] > 0) || 
                (!state.IsWhitesTurn && state.Cells[row, col] < 0))
                piecePositions.Add(new GridPos(row, col));
        }
        
        var foundCaptureMove = false;
        var simpleMoves = new List<FullMove>();
        foreach (GridPos pos in piecePositions)
        {
            List<FullMove> captures = FindCaptureMoves(state, pos);
            if(captures.Count > 0 || foundCaptureMove){
                foundCaptureMove = true;
                result.AddRange(captures);
            }
            else
            {
                sbyte cell = state.Cells[pos.row, pos.column];
                bool isWhite = cell > 0;
                bool isQueen = Math.Abs(cell) == 2;
                simpleMoves.AddRange(FindSimpleMoves(state, pos, isWhite, isQueen));
            }
        }

        return foundCaptureMove? result : simpleMoves;
    }

    #endregion

    #region NegaMax & Move Choosing
    
    private int NegaMax(BoardState state, int depth, int alpha, int beta, int ply)
    {
        List<FullMove> moves = GenerateMoves(state);
        if (moves.Count == 0) return -settings.winScore + ply;
        if (depth == 0) return Evaluate(state);

        foreach (FullMove move in moves)
        {
            int score = -NegaMax(ApplyFullMoveOnBoard(state, move), depth - 1, -beta, -alpha, ply + 1);
            if (score >= beta) return beta;
            if (score > alpha) alpha = score;
        }
        return alpha;
    }

    private FullMove ChooseMove(BoardState state, int depth)
    {
        FullMove best = null;
        int alpha = -settings.winScore - 1, beta = settings.winScore + 1;

        foreach (FullMove move in GenerateMoves(state))
        {
            int score = -NegaMax(ApplyFullMoveOnBoard(state, move), depth - 1, -beta, -alpha, 1);
            if (best == null || score > alpha)
            {
                alpha = score;
                best = move;
            }
        }
        return best;
    }
    
    #endregion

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

    private void HandleOnPiecesInitialized(List<Piece> blackPieces, List<Piece> whitePieces)
    {
        _currentState = new BoardState(CellsToMatrix(), true);
        if(LevelOptions.Instance.BotIsWhite) HandleOnTurnChanged(true);
    }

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
        if ((row == 7 && piece == -1) || (row == 0 && piece == 1))
            _currentState.Cells[move.LandPos.row, move.LandPos.column] *= 2;
    }

    private void HandleOnTurnChanged(bool isWhitesTurn)
    {
        _currentState.IsWhitesTurn = isWhitesTurn;
        if (isWhitesTurn == LevelOptions.Instance.BotIsWhite)
        {
            StartCoroutine(PlayMove());
        }
    }

    private IEnumerator PlayMove()
    {
        IsMoving = true;
        yield return null;
        yield return new WaitUntil(() => Piece.MovingCount == 0);
        var move = ChooseMove(_currentState, settings.depth);
        if (move == null) yield break;
        Events.RaiseOnCellPointerDown(_cells[move.StartPos.row, move.StartPos.column]);
        foreach (GridPos land in move.LandPositions)
        {
            yield return null;
            yield return new WaitUntil(() => Piece.MovingCount == 0);
            Events.RaiseOnCellPointerDown(_cells[land.row, land.column]);
        }
        IsMoving = false;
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

public class FullMove
{
    public GridPos StartPos;
    public List<GridPos> LandPositions;
    public List<GridPos> CapturedPieces;
    public bool IsCaptureMove => CapturedPieces?.Count > 0;

    public FullMove(GridPos startPos, List<GridPos> landPositions, List<GridPos> capturedPieces)
    {
        StartPos = startPos;
        LandPositions = landPositions;
        CapturedPieces = capturedPieces;
    }
}