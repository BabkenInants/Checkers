using System.Collections.Generic;
using UnityEngine;

public class BoardAndPiecesGenerator : MonoBehaviour
{
    [SerializeField] private AnimationsSettings animationsSettings;
    [SerializeField] private GameObject whiteCellPrefab;
    [SerializeField] private GameObject blackCellPrefab;
    [SerializeField] private GameObject whitePiecePrefab;
    [SerializeField] private GameObject blackPiecePrefab;
    [SerializeField] private Transform firstCell;
    private Cell[,] _cells = new Cell[8, 8];
    private List<Piece> _blackPieces = new ();
    private List<Piece> _whitePieces = new ();
    
    private void Start() => GenerateBoard();
    
    /// Generates the board cells, and links them respectively to _cells matrix
    private void GenerateBoard()
    {
        var isWhite = false;
        for (var row = 0; row < 8; row++)
        {
            for (var col = 0; col < 8; col++)
            {
                isWhite = !isWhite;
                if (row == 0 && col == 0) continue;
                var deltaPos = new Vector3(col, -row, 0);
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
    
    private void InstantiatePiece(int row, int col, Piece.Color color, bool isQueen = false)
    {
        if (_cells[row, col] != null && _cells[row, col].piece == null)
        {
            GameObject prefab = color == Piece.Color.Black ? blackPiecePrefab : whitePiecePrefab;
            var piece = Instantiate(prefab, _cells[row, col].transform.position, Quaternion.identity).GetComponent<Piece>();
            piece.position = new GridPos(row, col);
            if(isQueen) piece.Promote();
            _cells[row, col].piece = piece;
            piece.animationsSettings = animationsSettings;
            (color == Piece.Color.Black? _blackPieces : _whitePieces).Add(piece);
        }
    }
    
    /// Instantiating pieces in starting positions
    private void InstantiateDefaultPieces()
    {
        //Instantiating black pieces
        for (var row = 0; row < 3; row++)
            for (var col = 0; col < 8; col++)
                InstantiatePiece(row, col, Piece.Color.Black);
        
        //Instantiating white pieces
        for (var row = 5; row < 8; row++)
            for (var col = 0; col < 8; col++)
                InstantiatePiece(row, col, Piece.Color.White);

        Events.RaiseOnPiecesInitialized(_blackPieces, _whitePieces);
    }
    
    // DebugPosition
    private void InstantiateTestPosition()
    {
        InstantiatePiece(0, 3, Piece.Color.Black, true);
        InstantiatePiece(7, 4, Piece.Color.White, true);
        
        Events.RaiseOnPiecesInitialized(_blackPieces, _whitePieces);
    }
}