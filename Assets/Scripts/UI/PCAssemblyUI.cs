using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TechStoreSimulator;

public class PCAssemblyUI : MonoBehaviour
{
    const int PreviewLayer = 31;
    static readonly ComponentType[] SnapSlots = { ComponentType.CPU, ComponentType.Motherboard, ComponentType.RAM, ComponentType.GPU, ComponentType.Storage };
    public AssemblyController controller;
    public bool useSupplierCatalog;

    private readonly List<CustomerOrder> _orderQueue = new List<CustomerOrder>();
    private readonly List<PCComponentData> _cpuCatalog = new List<PCComponentData>();
    private readonly List<PCComponentData> _mbCatalog = new List<PCComponentData>();
    private readonly List<PCComponentData> _ramCatalog = new List<PCComponentData>();
    private readonly List<PCComponentData> _gpuCatalog = new List<PCComponentData>();
    private readonly List<PCComponentData> _ssdCatalog = new List<PCComponentData>();
    private readonly Dictionary<ComponentType, PCComponentData> _installedSlots = new Dictionary<ComponentType, PCComponentData>();
    private readonly Dictionary<ComponentType, Transform> _previewSlots = new Dictionary<ComponentType, Transform>();
    private readonly Dictionary<ComponentType, Button> _slotButtons = new Dictionary<ComponentType, Button>();
    private readonly Dictionary<ComponentType, Text> _slotLabels = new Dictionary<ComponentType, Text>();

    private PCComponentData _selectedCase;
    private PCComponentData _selectedPsu;

    private int _orderIndex;
    private int _cpuIndex;
    private int _mbIndex;
    private int _ramIndex;
    private int _gpuIndex;
    private int _ssdIndex;
    private bool _orderCompleted;
    private string _buildTicketId;

    private Text _orderReqText;
    private Text _cpuLabel;
    private Text _mbLabel;
    private Text _ramLabel;
    private Text _gpuLabel;
    private Text _ssdLabel;
    private Text _statsText;
    private Text _resultText;
    private Camera _previewCamera;
    private GameObject _previewRoot;
    private RenderTexture _previewTexture;

    private void Start()
    {
        if (controller == null)
            controller = FindFirstObjectByType<AssemblyController>();

        InitOrders();
        InitCatalog();
        if(useSupplierCatalog)InitSupplierCatalog();
        BuildFullUI();
        ApplyOrder(_orderIndex, syncOnly: true);
        if(useSupplierCatalog){SelectRecommendedBuild();UpdateAssemblyPreview();}
    }

    private void InitSupplierCatalog()
    {
        var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();
        var parts=campaign.balance.catalog.Where(p=>p.assemblyPart!=null&&p.assemblyPart.id==p.id).Select(p=>{var part=JsonUtility.FromJson<PCComponentData>(JsonUtility.ToJson(p.assemblyPart));part.price=GameManager.Instance.Products.GetProduct(p.id)?.price??p.retail;return part;}).ToList();
        void Fill(List<PCComponentData> list,ComponentType type){list.Clear();list.AddRange(parts.Where(p=>p.type==type));}
        Fill(_cpuCatalog,ComponentType.CPU);Fill(_mbCatalog,ComponentType.Motherboard);Fill(_ramCatalog,ComponentType.RAM);Fill(_gpuCatalog,ComponentType.GPU);Fill(_ssdCatalog,ComponentType.Storage);
        _selectedCase=parts.First(p=>p.type==ComponentType.Case);_selectedPsu=parts.First(p=>p.type==ComponentType.PSU);
        var ticket=campaign.ActivePcBuildTicket;
        if(ticket!=null&&!ticket.cancelled&&!ticket.completed)
        {
            _orderQueue.Clear();
            _orderQueue.Add(ticket.order);
            _buildTicketId=ticket.id;
        }
        else
        {
            _buildTicketId=null;
            foreach(var order in _orderQueue){order.budget*=25000;order.note="Chọn linh kiện trong kho để lắp bộ PC theo yêu cầu.";}
        }
    }
    private AssemblyValidationResult ValidateSelectedParts()
    {
        return ValidateParts(controller.installedComponents);
    }

    private AssemblyValidationResult ValidateParts(List<PCComponentData> parts)
    {
        var result=new AssemblyService().ValidateBuild(parts,controller.currentOrder);
        if(useSupplierCatalog)
            foreach(var part in parts)
                if(part!=null&&!GameManager.Instance.Products.HasStock(part.id,1))result.errors.Add("Not stocked: "+part.componentName);
        result.isValid=result.errors.Count==0;return result;
    }

    private void InitOrders()
    {
        _orderQueue.Clear();
        _orderQueue.Add(new CustomerOrder
        {
            customerName = "Le Hoang (Streamer)",
            budget = 1200,
            requiredPerformanceScore = 1600,
            requiredRamGB = 16,
            note = "Smooth 1440p gaming PC, LGA1700 socket, at least 16GB RAM"
        });
        _orderQueue.Add(new CustomerOrder
        {
            customerName = "Tran Minh (Student)",
            budget = 900,
            requiredPerformanceScore = 1500,
            requiredRamGB = 16,
            note = "Study and casual gaming PC under $900"
        });
        _orderQueue.Add(new CustomerOrder
        {
            customerName = "Nguyen An (Editor)",
            budget = 1450,
            requiredPerformanceScore = 1900,
            requiredRamGB = 16,
            note = "4K video editing, high performance and full compatibility"
        });
    }

    private void InitCatalog()
    {
        _selectedCase = new PCComponentData
        {
            id = "case_01",
            componentName = "NZXT H5 Flow Case",
            type = ComponentType.Case,
            price = 90,
            wattage = 0
        };

        _selectedPsu = new PCComponentData
        {
            id = "psu_01",
            componentName = "Corsair RM750e (750W)",
            type = ComponentType.PSU,
            price = 100,
            wattage = 750
        };

        _cpuCatalog.Add(new PCComponentData
        {
            id = "cpu_01",
            componentName = "Intel Core i5-13400F [LGA1700 | 600 perf | 65W] - $200",
            type = ComponentType.CPU,
            price = 200,
            performanceScore = 600,
            wattage = 65,
            cpuSocket = CpuSocket.LGA1700
        });
        _cpuCatalog.Add(new PCComponentData
        {
            id = "cpu_02",
            componentName = "AMD Ryzen 5 7600 [AM5 | 680 perf | 65W] - $230",
            type = ComponentType.CPU,
            price = 230,
            performanceScore = 680,
            wattage = 65,
            cpuSocket = CpuSocket.AM5
        });

        _mbCatalog.Add(new PCComponentData
        {
            id = "mb_01",
            componentName = "MSI B760M Pro [LGA1700 | DDR4 | 100 perf | 30W] - $140",
            type = ComponentType.Motherboard,
            price = 140,
            performanceScore = 100,
            wattage = 30,
            cpuSocket = CpuSocket.LGA1700,
            ramType = RamType.DDR4
        });
        _mbCatalog.Add(new PCComponentData
        {
            id = "mb_02",
            componentName = "ASUS B650M [AM5 | DDR5 | 120 perf | 35W] - $160",
            type = ComponentType.Motherboard,
            price = 160,
            performanceScore = 120,
            wattage = 35,
            cpuSocket = CpuSocket.AM5,
            ramType = RamType.DDR5
        });

        _ramCatalog.Add(new PCComponentData
        {
            id = "ram_01",
            componentName = "Kingston 16GB DDR4 [16GB | 150 perf | 10W] - $50",
            type = ComponentType.RAM,
            price = 50,
            performanceScore = 150,
            wattage = 10,
            ramType = RamType.DDR4,
            ramCapacityGB = 16
        });
        _ramCatalog.Add(new PCComponentData
        {
            id = "ram_02",
            componentName = "Corsair 16GB DDR5 [16GB | 180 perf | 12W] - $80",
            type = ComponentType.RAM,
            price = 80,
            performanceScore = 180,
            wattage = 12,
            ramType = RamType.DDR5,
            ramCapacityGB = 16
        });

        _gpuCatalog.Add(new PCComponentData
        {
            id = "gpu_01",
            componentName = "NVIDIA RTX 4060 Ti [800 perf | 160W] - $400",
            type = ComponentType.GPU,
            price = 400,
            performanceScore = 800,
            wattage = 160
        });
        _gpuCatalog.Add(new PCComponentData
        {
            id = "gpu_02",
            componentName = "RTX 4070 Ti Super [1200 perf | 285W] - $800",
            type = ComponentType.GPU,
            price = 800,
            performanceScore = 1200,
            wattage = 285
        });

        _ssdCatalog.Add(new PCComponentData
        {
            id = "ssd_01",
            componentName = "WD Black 1TB NVMe [100 perf | 5W] - $80",
            type = ComponentType.Storage,
            price = 80,
            performanceScore = 100,
            wattage = 5
        });
        _ssdCatalog.Add(new PCComponentData
        {
            id = "ssd_02",
            componentName = "Samsung 990 Pro 2TB [140 perf | 7W] - $150",
            type = ComponentType.Storage,
            price = 150,
            performanceScore = 140,
            wattage = 7
        });
    }

    private void ApplyOrder(int index, bool syncOnly)
    {
        if (controller == null || _orderQueue.Count == 0) return;

        _orderIndex = ((index % _orderQueue.Count) + _orderQueue.Count) % _orderQueue.Count;
        CustomerOrder src = _orderQueue[_orderIndex];

        controller.currentOrder = new CustomerOrder
        {
            customerName = src.customerName,
            budget = src.budget,
            requiredPerformanceScore = src.requiredPerformanceScore,
            requiredRamGB = src.requiredRamGB,
            note = src.note
        };

        _orderReqText.text =
            $"<b>Đơn {_orderIndex + 1}/{_orderQueue.Count}: {src.customerName}</b>\n" +
            $"Ngân sách tối đa: <b>{src.budget:N0} {(useSupplierCatalog ? "VND" : "USD")}</b>\n" +
            $"Hiệu năng tối thiểu: <b>{src.requiredPerformanceScore}</b>\n" +
            $"RAM tối thiểu: <b>{src.requiredRamGB} GB</b>\n" +
            $"Yêu cầu: {src.note}";

        if (syncOnly)
        {
            SyncComponentsToController();
        }
    }

    private void SyncComponentsToController()
    {
        if (controller == null||_cpuCatalog.Count==0||_mbCatalog.Count==0||_ramCatalog.Count==0||_gpuCatalog.Count==0||_ssdCatalog.Count==0) return;

        if(useSupplierCatalog)
        {
            controller.installedComponents=new List<PCComponentData>{_selectedCase,_selectedPsu};
            foreach(var type in SnapSlots)if(_installedSlots.TryGetValue(type,out var installed))controller.installedComponents.Add(installed);
        }
        else
        {
            controller.installedComponents = new List<PCComponentData>
            {
                _selectedCase,
                _cpuCatalog[_cpuIndex],
                _mbCatalog[_mbIndex],
                _ramCatalog[_ramIndex],
                _gpuCatalog[_gpuIndex],
                _ssdCatalog[_ssdIndex],
                _selectedPsu
            };
        }

        _cpuLabel.text = PartLabel("CPU", _cpuCatalog[_cpuIndex]);
        _mbLabel.text = PartLabel("Bo mạch chủ", _mbCatalog[_mbIndex]);
        _ramLabel.text = PartLabel("RAM", _ramCatalog[_ramIndex]);
        _gpuLabel.text = PartLabel("Card đồ họa", _gpuCatalog[_gpuIndex]);
        _ssdLabel.text = PartLabel("Ổ lưu trữ", _ssdCatalog[_ssdIndex]);

        PreviewStats();
    }

    private PCComponentData SelectedPart(ComponentType type)
    {
        switch(type)
        {
            case ComponentType.CPU:return _cpuCatalog.Count>0?_cpuCatalog[_cpuIndex]:null;
            case ComponentType.Motherboard:return _mbCatalog.Count>0?_mbCatalog[_mbIndex]:null;
            case ComponentType.RAM:return _ramCatalog.Count>0?_ramCatalog[_ramIndex]:null;
            case ComponentType.GPU:return _gpuCatalog.Count>0?_gpuCatalog[_gpuIndex]:null;
            case ComponentType.Storage:return _ssdCatalog.Count>0?_ssdCatalog[_ssdIndex]:null;
            default:return null;
        }
    }

    private List<PCComponentData> SelectedBuildParts()
    {
        if(!useSupplierCatalog)
            return new List<PCComponentData>{_selectedCase,_cpuCatalog[_cpuIndex],_mbCatalog[_mbIndex],_ramCatalog[_ramIndex],_gpuCatalog[_gpuIndex],_ssdCatalog[_ssdIndex],_selectedPsu};
        return new List<PCComponentData>{_selectedCase,_selectedPsu,SelectedPart(ComponentType.CPU),SelectedPart(ComponentType.Motherboard),SelectedPart(ComponentType.RAM),SelectedPart(ComponentType.GPU),SelectedPart(ComponentType.Storage)};
    }

    private void InstallSelectedSlot(ComponentType type)
    {
        if(!useSupplierCatalog||_orderCompleted)return;
        var part=SelectedPart(type);
        if(part==null)return;
        if(!GameManager.Instance.Products.HasStock(part.id,1))
        {
            _resultText.text="<color=#FBBF24><b>CHƯA CÓ LINH KIỆN</b></color>\nNhập và xếp "+part.componentName+" lên kệ trước khi lắp.";
            return;
        }
        _installedSlots[type]=part;
        SyncComponentsToController();
        UpdateAssemblyPreview();
    }

    private void BuildAssemblyPreview(RectTransform parent)
    {
        var previewPanel=CreatePanel(parent,new Vector2(.51f,.68f),new Vector2(.97f,.97f),new Color(.035f,.055f,.08f,1f));
        _previewImagePanel=previewPanel;
        var imageObject=new GameObject("PC Assembly 3D Preview",typeof(RectTransform),typeof(RawImage));
        imageObject.transform.SetParent(previewPanel,false);
        var image=imageObject.GetComponent<RawImage>();
        var imageRect=image.rectTransform;imageRect.anchorMin=Vector2.zero;imageRect.anchorMax=Vector2.one;imageRect.offsetMin=Vector2.zero;imageRect.offsetMax=Vector2.zero;

        _previewTexture=new RenderTexture(600,480,16,RenderTextureFormat.ARGB32){name="PC Assembly Preview Texture"};
        _previewTexture.Create();image.texture=_previewTexture;
        var cameraObject=new GameObject("PC Assembly Preview Camera");
        cameraObject.transform.SetParent(transform,false);
        _previewCamera=cameraObject.AddComponent<Camera>();
        _previewCamera.targetTexture=_previewTexture;_previewCamera.cullingMask=1<<PreviewLayer;
        _previewCamera.clearFlags=CameraClearFlags.SolidColor;_previewCamera.backgroundColor=new Color(.025f,.04f,.065f,1f);
        _previewCamera.orthographic=true;_previewCamera.orthographicSize=1.65f;_previewCamera.aspect=1.25f;
        _previewCamera.nearClipPlane=.1f;_previewCamera.farClipPlane=20f;

        _previewRoot=new GameObject("PC Assembly Preview Model");
        _previewRoot.transform.SetParent(transform,false);
        Vector3 previewOrigin=new Vector3(10000,10000,10000);
        _previewRoot.transform.position=previewOrigin;
        _previewCamera.transform.position=previewOrigin+new Vector3(0,3.4f,-4.5f);
        _previewCamera.transform.LookAt(previewOrigin+new Vector3(0,.25f,0));
        var lightObject=new GameObject("PC Assembly Preview Light");
        lightObject.transform.SetParent(transform,false);
        lightObject.transform.rotation=Quaternion.Euler(45,-25,0);
        var previewLight=lightObject.AddComponent<Light>();
        previewLight.type=LightType.Directional;previewLight.intensity=1.3f;previewLight.cullingMask=1<<PreviewLayer;

        CreatePreviewCube("PC case base",new Vector3(0,-.12f,0),new Vector3(2.45f,.18f,1.8f),new Color(.08f,.11f,.16f),_previewRoot.transform);
        CreatePreviewCube("PC case rear",new Vector3(0,.45f,.82f),new Vector3(2.45f,1.05f,.12f),new Color(.12f,.16f,.21f),_previewRoot.transform);
        CreatePreviewCube("Mainboard socket base",new Vector3(0,.02f,0),new Vector3(1.9f,.09f,1.42f),new Color(.12f,.16f,.19f),_previewRoot.transform);
        CreatePreviewCube("Board connector",new Vector3(-.84f,.09f,.3f),new Vector3(.06f,.09f,.6f),new Color(.8f,.55f,.15f),_previewRoot.transform);
        CreatePreviewSlot(ComponentType.CPU,new Vector3(-.38f,.12f,.28f),new Vector3(.37f,.12f,.37f),new Vector2(.08f,.55f),new Vector2(.34f,.78f));
        CreatePreviewSlot(ComponentType.Motherboard,new Vector3(0,.12f,0),new Vector3(1.78f,.1f,1.3f),new Vector2(.37f,.55f),new Vector2(.63f,.78f));
        CreatePreviewSlot(ComponentType.RAM,new Vector3(.49f,.12f,.28f),new Vector3(.2f,.12f,.62f),new Vector2(.66f,.55f),new Vector2(.92f,.78f));
        CreatePreviewSlot(ComponentType.GPU,new Vector3(.02f,.12f,-.35f),new Vector3(1.15f,.12f,.26f),new Vector2(.08f,.17f),new Vector2(.42f,.39f));
        CreatePreviewSlot(ComponentType.Storage,new Vector3(.65f,.12f,-.48f),new Vector3(.48f,.1f,.2f),new Vector2(.62f,.17f),new Vector2(.92f,.39f));
    }

    private void CreatePreviewSlot(ComponentType type,Vector3 position,Vector3 size,Vector2 anchorMin,Vector2 anchorMax)
    {
        var slot=new GameObject(type+" snap slot");
        slot.transform.SetParent(_previewRoot.transform,false);slot.transform.localPosition=position;
        _previewSlots[type]=slot.transform;
        CreatePreviewCube(type+" empty socket",Vector3.zero,size,new Color(.16f,.2f,.24f),slot.transform);

        var buttonObject=CreatePanel(_previewImagePanel,new Vector2(anchorMin.x,anchorMin.y),new Vector2(anchorMax.x,anchorMax.y),new Color(.05f,.1f,.15f,.9f)).gameObject;
        buttonObject.name="Snap Slot "+type;
        var button=buttonObject.AddComponent<Button>();button.onClick.AddListener(()=>InstallSelectedSlot(type));
        var text=CreateText(buttonObject.transform,Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),14,TextAnchor.MiddleCenter,Vector2.zero,Vector2.one,type+"\nGắn linh kiện");
        text.resizeTextForBestFit=true;text.resizeTextMinSize=10;text.resizeTextMaxSize=16;
        _slotButtons[type]=button;_slotLabels[type]=text;
    }

    private RectTransform _previewImagePanel;

    private static void CreatePreviewCube(string name,Vector3 position,Vector3 size,Color color,Transform parent)
    {
        var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);cube.name=name;cube.layer=PreviewLayer;
        var collider=cube.GetComponent<Collider>();if(collider){collider.enabled=false;Destroy(collider);}
        cube.transform.SetParent(parent,false);cube.transform.localPosition=position;cube.transform.localScale=size;
        var renderer=cube.GetComponent<Renderer>();
        if(renderer)
        {
            var properties=new MaterialPropertyBlock();renderer.GetPropertyBlock(properties);
            properties.SetColor("_BaseColor",color);properties.SetColor("_Color",color);renderer.SetPropertyBlock(properties);
        }
    }

    private void UpdateAssemblyPreview()
    {
        if(!useSupplierCatalog||!_previewRoot)return;
        foreach(var type in SnapSlots)
        {
            if(!_previewSlots.TryGetValue(type,out var slot))continue;
            var emptySocket=slot.Find(type+" empty socket");
            for(int i=slot.childCount-1;i>=0;i--)
                if(slot.GetChild(i)!=emptySocket)Destroy(slot.GetChild(i).gameObject);
            if(_installedSlots.TryGetValue(type,out var part))
            {
                if(emptySocket)emptySocket.gameObject.SetActive(false);
                Vector3 size=type switch
                {
                    ComponentType.CPU=>new Vector3(.28f,.12f,.28f),
                    ComponentType.Motherboard=>new Vector3(1.72f,.1f,1.24f),
                    ComponentType.RAM=>new Vector3(.12f,.12f,.52f),
                    ComponentType.GPU=>new Vector3(.96f,.12f,.22f),
                    _=>new Vector3(.4f,.1f,.16f)
                };
                Color color=type switch
                {
                    ComponentType.CPU=>new Color(.78f,.51f,.22f),
                    ComponentType.Motherboard=>new Color(.08f,.32f,.25f),
                    ComponentType.RAM=>new Color(.2f,.62f,.9f),
                    ComponentType.GPU=>new Color(.18f,.24f,.32f),
                    _=>new Color(.76f,.76f,.82f)
                };
                CreatePreviewCube(part.componentName,Vector3.zero,size,color,slot);
            }
            else if(emptySocket)emptySocket.gameObject.SetActive(true);
            if(_slotButtons.TryGetValue(type,out var button))
            {
                bool installed=_installedSlots.TryGetValue(type,out var installedPart);
                button.image.color=installed?new Color(.08f,.34f,.23f,.94f):new Color(.05f,.1f,.15f,.9f);
                string slotName=type==ComponentType.Motherboard?"Mainboard":type.ToString();
                _slotLabels[type].text=installed?slotName+"\n"+installedPart.componentName:slotName+"\nGắn linh kiện";
                button.interactable=!_orderCompleted;
            }
        }
    }

    private void OnDestroy()
    {
        if(_previewTexture){_previewTexture.Release();Destroy(_previewTexture);}
    }

    private void PreviewStats()
    {
        if (controller == null || controller.currentOrder == null) return;

        AssemblyValidationResult res = ValidateSelectedParts();

        var campaign=GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;
        int laborFee=useSupplierCatalog&&campaign?Mathf.Max(0,campaign.balance.pcAssemblyLaborFee):0;
        long payable=(long)res.totalPrice+laborFee;
        string budgetColor = payable <= controller.currentOrder.budget ? "#4ADE80" : "#F87171";
        string perfColor = res.totalPerformance >= controller.currentOrder.requiredPerformanceScore ? "#4ADE80" : "#FBBF24";
        string powerColor = res.totalPowerDraw <= res.psuCapacity ? "#4ADE80" : "#F87171";
        string currency=useSupplierCatalog?"VND":"USD";

        _statsText.text =
            $"<b>Tổng khách trả:</b> <color={budgetColor}><b>{payable:N0} {currency}</b></color> / {controller.currentOrder.budget:N0} {currency}\n" +
            $"<b>Hiệu năng:</b> <color={perfColor}><b>{res.totalPerformance}</b></color> / {controller.currentOrder.requiredPerformanceScore}\n" +
            $"<b>Công suất:</b> <color={powerColor}><b>{res.totalPowerDraw}W</b></color> / {res.psuCapacity}W";
        if(_resultText)
        {
            if(res.isValid)_resultText.text="<color=#4ADE80><b>Cấu hình đang đạt yêu cầu.</b></color>\nBấm KIỂM TRA CẤU HÌNH để xem kết quả cuối cùng.";
            else _resultText.text="<color=#FBBF24><b>Cần chỉnh:</b></color> "+FriendlyError(res.errors.FirstOrDefault())+(res.errors.Count>1?$"\nCòn {res.errors.Count-1} vấn đề khác.":"");
        }
    }

    private string PartLabel(string type,PCComponentData part)
    {
        string name=part.componentName??"Linh kiện";
        int bracket=name.IndexOf('[');if(bracket>=0)name=name.Substring(0,bracket).Trim();int dash=name.IndexOf(" - ");if(dash>=0)name=name.Substring(0,dash).Trim();
        string spec=part.type switch
        {
            ComponentType.CPU=>$"Chuẩn cắm {part.cpuSocket} • {part.performanceScore} điểm",
            ComponentType.Motherboard=>$"Chuẩn cắm {part.cpuSocket} • RAM {part.ramType}",
            ComponentType.RAM=>$"{part.ramCapacityGB} GB • {part.ramType}",
            ComponentType.GPU=>$"{part.performanceScore} điểm • {part.wattage}W",
            ComponentType.Storage=>$"{part.performanceScore} điểm • {part.wattage}W",
            _=>$"{part.wattage}W"
        };
        string currency=useSupplierCatalog?"VND":"USD";
        return $"<b>{type}:</b> {name}\n<size=16>{spec} • {part.price:N0} {currency}</size>";
    }

    private void SelectRecommendedBuild()
    {
        if(controller==null||_cpuCatalog.Count==0||_mbCatalog.Count==0||_ramCatalog.Count==0||_gpuCatalog.Count==0||_ssdCatalog.Count==0)
        {if(_resultText)_resultText.text="Chưa có đủ danh sách linh kiện để ghép cấu hình.";return;}
        int oldCpu=_cpuIndex,oldBoard=_mbIndex,oldRam=_ramIndex,oldGpu=_gpuIndex,oldSsd=_ssdIndex;
        int bestPrice=int.MaxValue,bestCpu=-1,bestBoard=-1,bestRam=-1,bestGpu=-1,bestSsd=-1;
        for(int c=0;c<_cpuCatalog.Count;c++)for(int b=0;b<_mbCatalog.Count;b++)for(int r=0;r<_ramCatalog.Count;r++)for(int g=0;g<_gpuCatalog.Count;g++)for(int s=0;s<_ssdCatalog.Count;s++)
        {
            _cpuIndex=c;_mbIndex=b;_ramIndex=r;_gpuIndex=g;_ssdIndex=s;SyncComponentsToController();
            var candidate=ValidateParts(SelectedBuildParts());
            if(candidate.isValid&&candidate.totalPrice<bestPrice){bestPrice=candidate.totalPrice;bestCpu=c;bestBoard=b;bestRam=r;bestGpu=g;bestSsd=s;}
        }
        if(bestCpu<0){_cpuIndex=oldCpu;_mbIndex=oldBoard;_ramIndex=oldRam;_gpuIndex=oldGpu;_ssdIndex=oldSsd;SyncComponentsToController();if(_resultText)_resultText.text="<color=#FBBF24><b>Chưa tìm được cấu hình đạt đơn.</b></color>\nKiểm tra hàng trong kho hoặc chọn linh kiện khác.";return;}
        _cpuIndex=bestCpu;_mbIndex=bestBoard;_ramIndex=bestRam;_gpuIndex=bestGpu;_ssdIndex=bestSsd;SyncComponentsToController();
        if(_resultText)_resultText.text="<color=#4ADE80><b>Đã tự chọn cấu hình đạt yêu cầu.</b></color>\nBạn có thể đổi từng món rồi bấm KIỂM TRA CẤU HÌNH.";
    }

    private static string FriendlyError(string error)
    {
        if(string.IsNullOrEmpty(error))return "Không rõ nguyên nhân.";
        if(error.StartsWith("Not stocked:"))return "Chưa đủ hàng trong kho: "+error.Substring("Not stocked:".Length).Trim();
        if(error.StartsWith("Socket mismatch:"))return "CPU và mainboard khác socket, không lắp vừa.";
        if(error.StartsWith("RAM mismatch:"))return "Loại RAM không tương thích với mainboard.";
        if(error.StartsWith("Power overload:"))return "Nguồn yếu hơn mức điện PC cần dùng.";
        if(error.StartsWith("Over budget:")||error.StartsWith("Over budget."))return "Tổng giá vượt ngân sách của đơn.";
        if(error.StartsWith("Insufficient performance:"))return "Hiệu năng chưa đạt yêu cầu của khách.";
        if(error.StartsWith("Insufficient RAM:"))return "Dung lượng RAM chưa đủ yêu cầu.";
        if(error.StartsWith("Missing component:"))return "Thiếu linh kiện: "+error.Substring("Missing component:".Length).Trim();
        if(error.StartsWith("Missing "))return "Thiếu linh kiện bắt buộc: "+error.Substring("Missing ".Length).TrimEnd('.');
        if(error.StartsWith("Too many components:"))return "Bạn chọn trùng loại linh kiện.";
        return error;
    }

    private void ValidateAndCompleteOrder()
    {
        if (controller == null) return;

        if (_orderCompleted)
        {
            _resultText.text = "<color=#4ADE80><b>ĐƠN ĐÃ HOÀN TẤT</b></color>\nChọn ĐƠN KẾ TIẾP để nhận yêu cầu lắp PC mới.";
            return;
        }

        SyncComponentsToController();
        if(!useSupplierCatalog)controller.CheckCurrentBuild();

        AssemblyValidationResult res = ValidateSelectedParts();

        if (res.isValid)
        {
            _resultText.text =
                "<color=#4ADE80><b>CẤU HÌNH ĐẠT</b></color>\n" +
                "Linh kiện tương thích, đủ hiệu năng và nằm trong ngân sách.";
            if(useSupplierCatalog)
            {
                var campaign=GameManager.Instance?GameManager.Instance.GetComponent<BusinessCampaign>():null;
                long total=(long)res.totalPrice+(campaign?Mathf.Max(0,campaign.balance.pcAssemblyLaborFee):0);
                if(total>controller.currentOrder.budget)
                {
                    _resultText.text="<color=#F87171><b>VƯỢT NGÂN SÁCH</b></color>\nTổng tiền gồm công lắp ráp vượt ngân sách. Hãy chọn linh kiện rẻ hơn.";
                    return;
                }
                if(!campaign)
                {
                    _resultText.text="<color=#F87171><b>KHÔNG CÓ DỮ LIỆU CỬA HÀNG</b></color>\nKhông thể ghi nhận đơn PC.";
                    return;
                }
                if(campaign.CompletePcBuild(controller.installedComponents,controller.currentOrder,_buildTicketId,out string message))
                {
                    _orderCompleted=true;
                    UpdateAssemblyPreview();
                    _resultText.text="<color=#4ADE80><b>ĐƠN PC ĐÃ BÁN</b></color>\n"+message;
                    _statsText.text="Đã trừ linh kiện khỏi kho và cộng doanh thu vào cửa hàng.";
                }
                else _resultText.text="<color=#F87171><b>CHƯA THỂ HOÀN TẤT</b></color>\n"+message;
            }
        }
        else
        {
            string errText = $"<color=#F87171><b>CẤU HÌNH CHƯA ĐẠT ({res.errors.Count} mục)</b></color>\n";
            foreach (string err in res.errors)
            {
                errText += "• " + FriendlyError(err) + "\n";
            }
            _resultText.text = errText;
        }
    }

    private void BuildFullUI()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        GameObject canvasObj = new GameObject("PCAssemblyCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.transform.SetParent(transform,false);
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Nen tong
        RectTransform root = CreatePanel(canvasObj.transform, Vector2.zero, Vector2.one, new Color(0.09f, 0.12f, 0.18f, 1f));

        // Header and a short instruction make the flow clear for first-time players.
        RectTransform topBar = CreatePanel(root, new Vector2(0.02f, 0.90f), new Vector2(0.98f, 0.97f), new Color(0.15f, 0.23f, 0.35f, 1f));
        CreateText(topBar, font, 28, TextAnchor.MiddleLeft, new Vector2(0.02f, 0f), new Vector2(0.98f, 1f),
            useSupplierCatalog?"<b>LẮP PC THEO ĐƠN</b>  <size=19>1. Chọn linh kiện  →  2. bấm khe để gắn  →  3. xác nhận và bán  •  ESC: đóng</size>":"<b>LẮP PC THEO ĐƠN</b>  <size=19>1. Chọn linh kiện  →  2. xem thông số  →  3. xác nhận và bán PC  •  ESC: đóng</size>");

        // Selectable components.
        RectTransform leftCol = CreatePanel(root, new Vector2(0.02f, 0.04f), new Vector2(0.58f, 0.88f), new Color(0.13f, 0.17f, 0.24f, 1f));
        CreateText(leftCol, font, useSupplierCatalog?20:23, TextAnchor.MiddleLeft, new Vector2(0.03f, 0.91f), new Vector2(0.97f, 0.98f), useSupplierCatalog?"Chọn linh kiện, rồi bấm đúng khe trên mainboard để gắn":"<b>1. Chọn linh kiện — thùng máy và nguồn đã có sẵn</b>");

        _cpuLabel = CreatePartCard(leftCol, font, 0.73f, _cpuCatalog.Count>1, () => { _cpuIndex = (_cpuIndex + 1) % _cpuCatalog.Count; SyncComponentsToController(); });
        _mbLabel = CreatePartCard(leftCol, font, 0.55f, _mbCatalog.Count>1, () => { _mbIndex = (_mbIndex + 1) % _mbCatalog.Count; SyncComponentsToController(); });
        _ramLabel = CreatePartCard(leftCol, font, 0.37f, _ramCatalog.Count>1, () => { _ramIndex = (_ramIndex + 1) % _ramCatalog.Count; SyncComponentsToController(); });
        _gpuLabel = CreatePartCard(leftCol, font, 0.19f, _gpuCatalog.Count>1, () => { _gpuIndex = (_gpuIndex + 1) % _gpuCatalog.Count; SyncComponentsToController(); });
        _ssdLabel = CreatePartCard(leftCol, font, 0.01f, _ssdCatalog.Count>1, () => { _ssdIndex = (_ssdIndex + 1) % _ssdCatalog.Count; SyncComponentsToController(); });

        // Customer requirements, live totals and validation feedback.
        RectTransform rightCol = CreatePanel(root, new Vector2(0.60f, 0.04f), new Vector2(0.98f, 0.88f), new Color(0.13f, 0.17f, 0.24f, 1f));

        // Customer requirements and order navigation.
        RectTransform reqBox = CreatePanel(rightCol, new Vector2(0.03f, 0.68f), new Vector2(useSupplierCatalog?0.48f:0.97f, 0.97f), new Color(0.18f, 0.24f, 0.34f, 1f));
        CreateText(reqBox, font, useSupplierCatalog?17:22, TextAnchor.MiddleLeft, new Vector2(0.03f, 0.78f), new Vector2(useSupplierCatalog?0.52f:0.61f, 0.96f), "<b>Đơn khách yêu cầu</b>");
        var nextOrderButton=CreateButton(reqBox, font, "ĐƠN KẾ TIẾP", new Color(0.26f, 0.35f, 0.50f, 1f),
            useSupplierCatalog?new Vector2(0.52f,0.79f):new Vector2(0.64f,0.79f), new Vector2(0.97f, 0.95f), () =>
            {
                _orderCompleted=false;
                _installedSlots.Clear();
                ApplyOrder(_orderIndex + 1, syncOnly: true);
                SelectRecommendedBuild();
                UpdateAssemblyPreview();
            });
        nextOrderButton.interactable=!useSupplierCatalog||string.IsNullOrEmpty(_buildTicketId);
        _orderReqText = CreateText(reqBox, font, useSupplierCatalog?17:20, TextAnchor.UpperLeft, new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.75f), "");
        if(useSupplierCatalog)BuildAssemblyPreview(rightCol);

        // Live summary.
        RectTransform statBox = CreatePanel(rightCol, new Vector2(0.03f, 0.49f), new Vector2(0.97f, 0.66f), new Color(0.18f, 0.24f, 0.34f, 1f));
        _statsText = CreateText(statBox, font, 21, TextAnchor.MiddleLeft, new Vector2(0.03f, 0.08f), new Vector2(0.97f, 0.92f), "");

        // Current blockers or final validation result.
        RectTransform resBox = CreatePanel(rightCol, new Vector2(0.03f, 0.23f), new Vector2(0.97f, 0.47f), new Color(0.08f, 0.10f, 0.14f, 1f));
        _resultText = CreateText(resBox, font, 20, TextAnchor.UpperLeft, new Vector2(0.03f, 0.06f), new Vector2(0.97f, 0.94f),
            "Chọn linh kiện bên trái. Bảng này sẽ chỉ ra cấu hình đang đạt hay cần sửa.");

        CreateButton(rightCol, font, "TỰ CHỌN CẤU HÌNH ĐẠT ĐƠN", new Color(0.20f, 0.45f, 0.78f, 1f),
            new Vector2(0.03f, 0.02f), new Vector2(0.49f, 0.105f), SelectRecommendedBuild);
        CreateButton(rightCol, font, useSupplierCatalog?"XÁC NHẬN & BÁN PC":"KIỂM TRA CẤU HÌNH", new Color(0.15f, 0.60f, 0.35f, 1f),
            new Vector2(0.51f, 0.02f), new Vector2(0.97f, 0.21f), ValidateAndCompleteOrder);
        CreateText(rightCol,font,14,TextAnchor.MiddleCenter,new Vector2(0.03f,0.115f),new Vector2(0.49f,0.21f),useSupplierCatalog?"Đạt yêu cầu sẽ trừ hàng và ghi doanh thu":"Tự ghép linh kiện theo yêu cầu");
    }

    private Text CreatePartCard(Transform parent, Font font, float yMin, bool hasAlternatives, UnityEngine.Events.UnityAction onSwitch)
    {
        RectTransform card = CreatePanel(parent, new Vector2(0.03f, yMin), new Vector2(0.97f, yMin + 0.16f), new Color(0.19f, 0.25f, 0.35f, 1f));
        Text label = CreateText(card, font, 20, TextAnchor.MiddleLeft, new Vector2(0.03f, 0.06f), new Vector2(hasAlternatives?0.79f:0.97f, 0.94f), "");
        if(hasAlternatives)CreateButton(card, font, "ĐỔI", new Color(0.30f, 0.38f, 0.52f, 1f), new Vector2(0.81f, 0.18f), new Vector2(0.97f, 0.82f), onSwitch);
        return label;
    }

    private RectTransform CreatePanel(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject obj = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        obj.GetComponent<Image>().color = color;
        return rt;
    }

    private Text CreateText(Transform parent, Font font, int fontSize, TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, string content)
    {
        GameObject obj = new GameObject("Text", typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Text txt = obj.GetComponent<Text>();
        txt.font = font;
        txt.fontSize = fontSize;
        txt.alignment = align;
        txt.color = Color.white;
        txt.supportRichText = true;
        txt.text = content;
        return txt;
    }

    private Button CreateButton(Transform parent, Font font, string label, Color bgColor, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform rt = CreatePanel(parent, anchorMin, anchorMax, bgColor);
        Button btn = rt.gameObject.AddComponent<Button>();
        btn.onClick.AddListener(onClick);
        CreateText(rt, font, 19, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, $"<b>{label}</b>");
        return btn;
    }
}
