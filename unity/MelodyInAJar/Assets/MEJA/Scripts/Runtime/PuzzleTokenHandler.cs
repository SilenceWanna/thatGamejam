using UnityEngine;
using UnityEngine.EventSystems;

namespace MEJA
{
    /// <summary>把声音库与槽位的点击和拖放事件转交给同一个音序器。</summary>
    public sealed class PuzzleTokenHandler : MonoBehaviour, IPointerDownHandler, IPointerClickHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        private PuzzleUi ui;
        private SoundFragment? libraryId;
        private int slotIndex = -1;
        private bool dragged;
        private SoundFragment? draggingId;

        /// <summary>绑定声音库图标或排序槽位。</summary>
        public void Configure(PuzzleUi panel, SoundFragment? fragment, int slot)
        {
            ui = panel;
            libraryId = fragment;
            slotIndex = slot;
        }

        public void OnPointerDown(PointerEventData eventData) { dragged = false; }

        /// <summary>点击声音库试听，点击槽位放入或移除。</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (dragged) return;
            if (slotIndex >= 0) ui.ClickSlot(slotIndex);
            else if (libraryId.HasValue) ui.ClickLibrary(libraryId.Value);
        }

        /// <summary>拖动时只显示透明背景的图标影像。</summary>
        public void OnBeginDrag(PointerEventData eventData)
        {
            draggingId = slotIndex >= 0 ? ui.GetSlot(slotIndex) : libraryId;
            if (!draggingId.HasValue || !ui.CanDrag(draggingId.Value)) return;
            dragged = true;
            ui.BeginDrag(draggingId.Value, eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragged) ui.MoveDrag(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (dragged) ui.EndDrag();
            draggingId = null;
        }

        /// <summary>在槽位松手时复用统一的放入和交换规则。</summary>
        public void OnDrop(PointerEventData eventData)
        {
            if (slotIndex < 0 || eventData.pointerDrag == null) return;
            PuzzleTokenHandler source = eventData.pointerDrag.GetComponent<PuzzleTokenHandler>();
            if (source != null && source.dragged && source.draggingId.HasValue)
                ui.Place(source.draggingId.Value, slotIndex);
        }
    }
}
