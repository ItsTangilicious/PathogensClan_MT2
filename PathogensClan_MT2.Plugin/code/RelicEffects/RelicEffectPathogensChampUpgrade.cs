using System.Collections;
using System.Collections.Generic;
using TrainworksReloaded.Base;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace PathogensClan_MT2.Plugin
{
    public sealed class RelicEffectPathogensChampUpgrade : RelicEffectBase, IRelicEffect
    {
        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            return [];
        }
    }
}