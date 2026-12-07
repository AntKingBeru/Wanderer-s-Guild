// Where a card's picture box gets its choices (Strategy): the assets it lists, how each one looks, and whether it's the right size.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public interface IPictureSource
    {
        // The box's picture area in UI px — also what "right size" means.
        Vector2Int Size { get; }

        // Where the picker looks, and how the right size reads ("16×16 sprites").
        string Folder { get; }
        string SizeLabel { get; }

        // Every choice under the folder, by name.
        List<Object> Load();

        // What the box and the picker show for a choice (null = nothing to show).
        Sprite Preview(Object item);

        bool IsRightSize(Object item);
    }
}