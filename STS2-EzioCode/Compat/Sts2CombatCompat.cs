// STS2 0.104+ 将战斗 hook 的 CombatState 参数改为 ICombatState。
#if !STS2_AT_LEAST_0_104_0
global using Sts2CombatState = MegaCrit.Sts2.Core.Combat.CombatState;
#else
global using Sts2CombatState = MegaCrit.Sts2.Core.Combat.ICombatState;
#endif
