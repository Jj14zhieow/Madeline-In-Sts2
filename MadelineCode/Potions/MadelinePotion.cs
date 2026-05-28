using BaseLib.Abstracts;
using BaseLib.Utils;
using Madeline.MadelineCode.Character;

namespace Madeline.MadelineCode.Potions;

[Pool(typeof(MadelinePotionPool))]
public abstract class MadelinePotion : CustomPotionModel;