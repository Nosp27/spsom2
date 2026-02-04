using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Configuration;
using Assets.Scripts.Narrative;
using Assets.Scripts.Upgrades;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using Button = UnityEngine.UI.Button;

namespace Assets.Scripts.UIs
{
    public class InventoryDragManager : MonoBehaviour
    {
        class DraggableAttachment
        {
            public InventoryDrag d;
            public InventoryModuleCell c;
        }

        public bool onStart;

        public RectTransform placeholdersParent;
        public RectTransform cellsParent;

        public List<InventoryDrag> draggables;
        public InventoryModuleCell[] cells;
        private List<DraggableAttachment> attachments = new();
        private HashSet<RectTransform> unboundPlaceholders = new();

        public UnityEvent<string> OnUpgradeAttached = new();
        public UnityEvent<string> OnUpgradeDetached = new();

        public Button doneBtn;

        public static string savePath = "Saves/blueprint_ipad_conf.json";
        
        [ContextMenu("Rm saved layout conf")]
        public void RmSavedLayoutConf()
        {
            ConfigOpts.Rm(savePath);
        }

        private void Start()
        {
            if (onStart)
            {
                Attach();
            }
        }

        public async void Attach()
        {
            var mainCam = Camera.main;
            var ipad = Instantiate(Resources.Load<GameObject>("UIs/UpgradeIpad"), mainCam.transform);
            ipad.transform.localPosition = new Vector3(0, -15, 30);
            ipad.transform.LookAt(ipad.transform.position - mainCam.transform.forward, mainCam.transform.up);
            await ipad.GetComponent<InventoryDragManager>().RunInteractive(new []{"Progression/U_HP_ADD_MID", "Progression/U_WEP_CANNON"});
            Destroy(ipad);
        }

        public async UniTask<IpadAttachmentConf[]> RunInteractive(string[] upgradeResPaths)
        {
            draggables = new();
            cells = GetComponentsInChildren<InventoryModuleCell>();
            unboundPlaceholders =
                Enumerable.ToHashSet(Enumerable
                        .Range(0, placeholdersParent.childCount)
                        .Select(i => placeholdersParent.GetChild(i).GetComponent<RectTransform>()));

            var attConfs = ConfigOpts.Load<IpadAttachmentConf[]>(savePath);
            if (attConfs != default)
            {
                foreach (var attConf in attConfs)
                {
                    AddDraggable(attConf);
                }
            }
            else
            {
                Debug.LogWarning("save file not found");
            }

            foreach (var upg in upgradeResPaths)
            {
                AddDraggable(upg);
            }

            await doneBtn.OnClickAsync();
            var ret = attachments.Select(
                att => new IpadAttachmentConf
                {
                    cellUIName = att.c.name,
                    resourcePath = att.d.resourcePath,
                    preferredHomeUIName = att.d.home.name
                }
            ).ToArray();
            ConfigOpts.Save(ret, savePath);
            return ret;
        }

        public void AddDraggable(string resource)
        {
            AddDraggable(
                new IpadAttachmentConf
                {
                    cellUIName = null,
                    resourcePath = resource,
                    preferredHomeUIName = null,
                }
            );
        }

        private void AddDraggable(IpadAttachmentConf conf)
        {
            if (unboundPlaceholders.Count == 0)
            {
                throw new Exception("No free placeholders on ipad");
            }

            var prefab = Resources.Load<BaseShipUpgrade>(conf.resourcePath)?.UIPrefabRef;
            
            if (!prefab)
            {
                throw new Exception($"No prefab {conf.resourcePath}");
            }
            
            var ins = Instantiate(prefab, cellsParent);

            RectTransform home;
            if (!string.IsNullOrEmpty(conf.preferredHomeUIName))
            {
                home = unboundPlaceholders.First(x => x.name == conf.preferredHomeUIName);
            }
            else
            {
                home = unboundPlaceholders.First();
            }

            var d = ins.AddComponent<InventoryDrag>();
            d.resourcePath = conf.resourcePath;
            d.home = home;
            d.rt = d.GetComponent<RectTransform>();
            d.SyncShadow(false);
            unboundPlaceholders.Remove(home);

            if (string.IsNullOrEmpty(conf.cellUIName))
            {
                d.MoveToHomePosition(false);
            }
            else
            {
                var cell = cells.First(x => x.name == conf.cellUIName);
                var cellPosition = cell.GetComponent<RectTransform>().anchoredPosition;
                d.MoveToPosition(cellPosition, true, false);
                attachments.Add(new DraggableAttachment { d = d, c = cell });
            }

            draggables.Add(d);
            d.OnDragStart.AddListener(AnyDragStartListener);
            d.OnDragEnd.AddListener(AnyDragEndListener);
        }

        private void AnyDragStartListener(InventoryDrag d)
        {
            SetHighlights(d);
        }

        private void AnyDragEndListener(InventoryDrag d)
        {
            SetHighlights(null);
            MaybeDetach(d);

            bool attachOk = false;
            foreach (var c in cells)
            {
                if (c.IsPointerOver)
                {
                    attachOk = Attach(d, c);
                    break;
                }
            }

            if (!attachOk)
            {
                d.MoveToHomePosition(true);
            }
        }

        private bool Attach(InventoryDrag d, InventoryModuleCell c, bool tween = true)
        {
            foreach (var att in attachments)
            {
                if (att.c == c)
                {
                    return false;
                }
            }

            if (!Fits(d, c))
            {
                return false;
            }

            d.MoveToPosition(c.GetComponent<RectTransform>().anchoredPosition, true, tween: tween);
            attachments.Add(new DraggableAttachment { d = d, c = c });
            c.active = false;
            var gel = d.GetComponent<GameEventLabels>();
            if (gel != null)
            {
                OnUpgradeAttached.Invoke(gel.labels.upgradeResource);
            }

            return true;
        }

        private void MaybeDetach(InventoryDrag d)
        {
            foreach (var att in attachments)
            {
                if (att.d == d)
                {
                    attachments.Remove(att);
                    att.c.active = true;
                    d.MoveToHomePosition(true);
                    var gel = d.GetComponent<GameEventLabels>();
                    if (gel != null)
                    {
                        OnUpgradeDetached.Invoke(gel.labels.upgradeResource);
                    }

                    break;
                }
            }
        }

        private bool Fits(InventoryDrag d, InventoryModuleCell c)
        {
            var ld = d.GetComponent<GameEventLabels>().labels;
            var lc = c.GetComponent<GameEventLabels>().labels;
            if (lc.size == "big")
            {
                return true;
            }

            if (ld.size == "small")
            {
                return true;
            }

            if (lc.size == "medium")
            {
                return ld.size == "medium";
            }

            return false;
        }

        public void SetHighlights(InventoryDrag d)
        {
            foreach (var c in cells)
            {
                bool target = c.active && d != null && Fits(d, c);
                c.ToggleHighlight(target);
            }
        }
    }
}