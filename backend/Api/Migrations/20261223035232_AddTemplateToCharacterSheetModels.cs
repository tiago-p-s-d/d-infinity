using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateToCharacterSheetModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "template",
                table: "character_sheet_models",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
UPDATE character_sheet_models
SET template = '<sheet bg-color=""#f5efe2"" text-color=""#1c1917"" padding=""14px"" accent-color=""#8c1d18"">
  <page title=""Página 1 · Principal"">
    <header border=""2px solid #2c2520"" bg-color=""#fffdf8"" padding=""10px"" border-radius=""6px"">
      <grid cols=""12"" gap=""10px"">
        <col span=""4"" gap=""4px"">
          <logo text=""DUNGEONS &amp; DRAGONS 5E"" text-color=""#8c1d18"" font-weight=""900"" font-size=""11px"" />
          <field bind=""character_name"" label=""NOME DO PERSONAGEM"" font-size=""17px"" font-weight=""700"" />
        </col>
        <col span=""8"">
          <grid cols=""3"" gap=""6px"">
            <compendium-select bind=""class_id"" source=""classes"" label=""CLASSE"" />
            <field bind=""background"" label=""ANTECEDENTE"" />
            <field bind=""player_name"" label=""NOME DO JOGADOR"" />
            <compendium-select bind=""race_id"" source=""races"" label=""RAÇA"" />
            <field bind=""alignment"" label=""TENDÊNCIA"" />
            <field bind=""level"" type=""number"" label=""NÍVEL / XP"" />
          </grid>
        </col>
      </grid>
    </header>

    <grid cols=""3"" gap=""12px"">
      <col gap=""8px"">
        <row gap=""8px"">
          <col width=""86px"" gap=""6px"">
            <ability-box bind=""strength"" label=""FORÇA"" />
            <ability-box bind=""dexterity"" label=""DESTREZA"" />
            <ability-box bind=""constitution"" label=""CONSTITUIÇÃO"" />
            <ability-box bind=""intelligence"" label=""INTELIGÊNCIA"" />
            <ability-box bind=""wisdom"" label=""SABEDORIA"" />
            <ability-box bind=""charisma"" label=""CARISMA"" />
          </col>
          <col gap=""6px"">
            <checkbox bind=""inspiration"" label=""INSPIRAÇÃO"" />
            <stat-pill bind=""proficiency_bonus"" label=""BÔNUS DE PROFICIÊNCIA"" />
            <box title=""TESTES DE RESISTÊNCIA"" shape=""parchment-box"">
              <check-row bind=""save_strength"" label=""Força"" formula=""mod(strength) + prof(save_strength)"" />
              <check-row bind=""save_dexterity"" label=""Destreza"" formula=""mod(dexterity) + prof(save_dexterity)"" />
              <check-row bind=""save_constitution"" label=""Constituição"" formula=""mod(constitution) + prof(save_constitution)"" />
              <check-row bind=""save_intelligence"" label=""Inteligência"" formula=""mod(intelligence) + prof(save_intelligence)"" />
              <check-row bind=""save_wisdom"" label=""Sabedoria"" formula=""mod(wisdom) + prof(save_wisdom)"" />
              <check-row bind=""save_charisma"" label=""Carisma"" formula=""mod(charisma) + prof(save_charisma)"" />
            </box>
            <box title=""PERÍCIAS"" shape=""parchment-box"">
              <check-row bind=""skill_acrobatics"" label=""Acrobacia"" tag=""(Des)"" formula=""mod(dexterity) + prof(skill_acrobatics)"" />
              <check-row bind=""skill_arcana"" label=""Arcanismo"" tag=""(Int)"" formula=""mod(intelligence) + prof(skill_arcana)"" />
              <check-row bind=""skill_athletics"" label=""Atletismo"" tag=""(For)"" formula=""mod(strength) + prof(skill_athletics)"" />
              <check-row bind=""skill_performance"" label=""Atuação"" tag=""(Car)"" formula=""mod(charisma) + prof(skill_performance)"" />
              <check-row bind=""skill_deception"" label=""Blefar"" tag=""(Car)"" formula=""mod(charisma) + prof(skill_deception)"" />
              <check-row bind=""skill_stealth"" label=""Furtividade"" tag=""(Des)"" formula=""mod(dexterity) + prof(skill_stealth)"" />
              <check-row bind=""skill_history"" label=""História"" tag=""(Int)"" formula=""mod(intelligence) + prof(skill_history)"" />
              <check-row bind=""skill_intimidation"" label=""Intimidação"" tag=""(Car)"" formula=""mod(charisma) + prof(skill_intimidation)"" />
              <check-row bind=""skill_insight"" label=""Intuição"" tag=""(Sab)"" formula=""mod(wisdom) + prof(skill_insight)"" />
              <check-row bind=""skill_investigation"" label=""Investigação"" tag=""(Int)"" formula=""mod(intelligence) + prof(skill_investigation)"" />
              <check-row bind=""skill_animal_handling"" label=""Lidar com Animais"" tag=""(Sab)"" formula=""mod(wisdom) + prof(skill_animal_handling)"" />
              <check-row bind=""skill_medicine"" label=""Medicina"" tag=""(Sab)"" formula=""mod(wisdom) + prof(skill_medicine)"" />
              <check-row bind=""skill_nature"" label=""Natureza"" tag=""(Int)"" formula=""mod(intelligence) + prof(skill_nature)"" />
              <check-row bind=""skill_perception"" label=""Percepção"" tag=""(Sab)"" formula=""mod(wisdom) + prof(skill_perception)"" />
              <check-row bind=""skill_persuasion"" label=""Persuasão"" tag=""(Car)"" formula=""mod(charisma) + prof(skill_persuasion)"" />
              <check-row bind=""skill_sleight_of_hand"" label=""Prestidigitação"" tag=""(Des)"" formula=""mod(dexterity) + prof(skill_sleight_of_hand)"" />
              <check-row bind=""skill_religion"" label=""Religião"" tag=""(Int)"" formula=""mod(intelligence) + prof(skill_religion)"" />
              <check-row bind=""skill_survival"" label=""Sobrevivência"" tag=""(Sab)"" formula=""mod(wisdom) + prof(skill_survival)"" />
            </box>
          </col>
        </row>
        <stat-pill bind=""passive_perception"" label=""SABEDORIA PASSIVA (PERCEPÇÃO)"" formula=""10 + mod(wisdom) + prof(skill_perception)"" readonly=""true"" />
        <box title=""IDIOMAS E OUTRAS PROFICIÊNCIAS"" shape=""parchment-box"">
          <textarea bind=""proficiencies_languages"" rows=""4"" />
        </box>
      </col>

      <col gap=""8px"">
        <grid cols=""3"" gap=""6px"">
          <shield-stat bind=""ac"" label=""CLASSE ARMD"" />
          <box title=""INICIATIVA"" shape=""parchment-box""><field bind=""initiative"" type=""number"" alignment=""center"" font-size=""18px"" font-weight=""800"" /></box>
          <box title=""DESLOC."" shape=""parchment-box""><field bind=""speed"" type=""number"" alignment=""center"" font-size=""18px"" font-weight=""800"" /></box>
        </grid>
        <box title=""PONTOS DE VIDA ATUAIS"" shape=""parchment-box"">
          <field bind=""hp_max"" type=""number"" label=""PV Totais"" />
          <field bind=""hp"" type=""number"" token-bar=""true"" alignment=""center"" font-size=""22px"" font-weight=""800"" />
        </box>
        <box title=""PONTOS DE VIDA TEMPORÁRIOS"" shape=""parchment-box"">
          <field bind=""hp_temp"" type=""number"" alignment=""center"" />
        </box>
        <grid cols=""2"" gap=""6px"">
          <box title=""DADOS DE VIDA"" shape=""parchment-box""><field bind=""hit_dice"" label=""Total"" /></box>
          <box title=""TESTES CONTRA A MORTE"" shape=""parchment-box"">
            <circles bind=""ds_success"" count=""3"" label=""SUCESSOS"" />
            <circles bind=""ds_fail"" count=""3"" label=""FRACASSOS"" />
          </box>
        </grid>
        <box title=""ATAQUES E MAGIAS"" shape=""parchment-box"">
          <table-rows bind=""attacks"" cols=""NOME,BÔNUS,DANO / TIPO"" rows=""4"" />
        </box>
        <box title=""EQUIPAMENTO"" shape=""parchment-box"">
          <compendium-select bind=""equipment_ids"" source=""inventory_items"" multiple=""true"" label=""Itens do Compêndio"" />
          <row gap=""8px"">
            <col width=""62px"" gap=""4px"">
              <coin-slot bind=""cp"" label=""PC"" />
              <coin-slot bind=""sp"" label=""PP"" />
              <coin-slot bind=""ep"" label=""PE"" />
              <coin-slot bind=""gp"" label=""PO"" />
              <coin-slot bind=""pp"" label=""PL"" />
            </col>
            <textarea bind=""equipment"" rows=""6"" />
          </row>
        </box>
      </col>

      <col gap=""8px"">
        <box title=""TRAÇOS DE PERSONALIDADE"" shape=""parchment-box""><textarea bind=""personality_traits"" rows=""2"" /></box>
        <box title=""IDEAIS"" shape=""parchment-box""><textarea bind=""ideals"" rows=""2"" /></box>
        <box title=""LIGAÇÕES"" shape=""parchment-box""><textarea bind=""bonds"" rows=""2"" /></box>
        <box title=""DEFEITOS"" shape=""parchment-box""><textarea bind=""flaws"" rows=""2"" /></box>
        <box title=""CARACTERÍSTICAS E HABILIDADES"" shape=""parchment-box""><textarea bind=""notes"" rows=""13"" /></box>
      </col>
    </grid>
  </page>

  <page title=""Página 2 · História &amp; Aparência"">
    <header border=""2px solid #2c2520"" bg-color=""#fffdf8"" padding=""10px"" border-radius=""6px"">
      <grid cols=""12"" gap=""8px"">
        <col span=""4""><field bind=""character_name"" label=""NOME DO PERSONAGEM"" font-size=""16px"" font-weight=""700"" /></col>
        <col span=""8"">
          <grid cols=""3"" gap=""6px"">
            <field bind=""age"" label=""IDADE"" />
            <field bind=""height"" label=""ALTURA"" />
            <field bind=""weight"" label=""PESO"" />
            <field bind=""eyes"" label=""OLHOS"" />
            <field bind=""skin"" label=""PELE"" />
            <field bind=""hair"" label=""CABELOS"" />
          </grid>
        </col>
      </grid>
    </header>
    <grid cols=""2"" gap=""12px"">
      <col gap=""8px"">
        <box title=""APARÊNCIA DO PERSONAGEM"" shape=""parchment-box""><image-box bind=""appearance_img"" label=""URL do Retrato"" /></box>
        <box title=""HISTÓRIA DO PERSONAGEM"" shape=""parchment-box""><textarea bind=""backstory"" rows=""12"" /></box>
      </col>
      <col gap=""8px"">
        <box title=""ALIADOS E ORGANIZAÇÕES"" shape=""parchment-box""><textarea bind=""allies_organizations"" rows=""7"" /></box>
        <box title=""OUTRAS CARACTERÍSTICAS E HABILIDADES"" shape=""parchment-box""><textarea bind=""additional_features"" rows=""6"" /></box>
        <box title=""TESOURO"" shape=""parchment-box""><textarea bind=""treasure"" rows=""5"" /></box>
      </col>
    </grid>
  </page>

  <page title=""Página 3 · Magias"">
    <header border=""2px solid #2c2520"" bg-color=""#fffdf8"" padding=""10px"" border-radius=""6px"">
      <grid cols=""4"" gap=""8px"">
        <field bind=""spellcasting_class"" label=""CLASSE DE CONJURADOR"" />
        <field bind=""spellcasting_ability"" label=""HABILIDADE CHAVE"" />
        <field bind=""spell_save_dc"" type=""number"" label=""CD DO TR"" alignment=""center"" />
        <field bind=""spell_attack_bonus"" label=""BÔNUS DE ATAQUE"" alignment=""center"" />
      </grid>
    </header>
    <box title=""MAGIAS CONHECIDAS (COMPÊNDIO)"" shape=""parchment-box"">
      <compendium-select bind=""known_spells"" source=""spells"" multiple=""true"" label=""Adicionar magia"" />
    </box>
    <grid cols=""3"" gap=""10px"">
      <col gap=""8px"">
        <spell-group level=""0"" label=""TRUQUES"" bind=""spells_0"" lines=""6"" />
        <spell-group level=""1"" label=""NÍVEL 1"" slots-bind=""slots_1"" used-bind=""used_1"" bind=""spells_1"" lines=""8"" />
        <spell-group level=""2"" label=""NÍVEL 2"" slots-bind=""slots_2"" used-bind=""used_2"" bind=""spells_2"" lines=""8"" />
      </col>
      <col gap=""8px"">
        <spell-group level=""3"" label=""NÍVEL 3"" slots-bind=""slots_3"" used-bind=""used_3"" bind=""spells_3"" lines=""8"" />
        <spell-group level=""4"" label=""NÍVEL 4"" slots-bind=""slots_4"" used-bind=""used_4"" bind=""spells_4"" lines=""8"" />
        <spell-group level=""5"" label=""NÍVEL 5"" slots-bind=""slots_5"" used-bind=""used_5"" bind=""spells_5"" lines=""6"" />
      </col>
      <col gap=""8px"">
        <spell-group level=""6"" label=""NÍVEL 6"" slots-bind=""slots_6"" used-bind=""used_6"" bind=""spells_6"" lines=""6"" />
        <spell-group level=""7"" label=""NÍVEL 7"" slots-bind=""slots_7"" used-bind=""used_7"" bind=""spells_7"" lines=""6"" />
        <spell-group level=""8"" label=""NÍVEL 8"" slots-bind=""slots_8"" used-bind=""used_8"" bind=""spells_8"" lines=""5"" />
        <spell-group level=""9"" label=""NÍVEL 9"" slots-bind=""slots_9"" used-bind=""used_9"" bind=""spells_9"" lines=""5"" />
      </col>
    </grid>
  </page>
</sheet>'
WHERE is_global = 1 AND name = 'D&D 5e Standard Sheet';

UPDATE character_sheet_models
SET template = '<sheet bg-color=""#f4efe6"" text-color=""#1f1b18"" padding=""14px"" accent-color=""#5a1e18"">
  <page title=""Page 1 · Core &amp; Combat"">
    <header border=""2px solid #5a1e18"" bg-color=""#5a1e18"" text-color=""#ffffff"" padding=""10px"" border-radius=""6px"">
      <logo text=""PATHFINDER 2E"" text-color=""#f3d28f"" font-weight=""900"" font-size=""11px"" />
      <grid cols=""12"" gap=""8px"">
        <col span=""4""><field bind=""character_name"" label=""CHARACTER NAME"" /></col>
        <col span=""3""><compendium-select bind=""race_id"" source=""races"" label=""ANCESTRY"" /></col>
        <col span=""3""><compendium-select bind=""class_id"" source=""classes"" label=""CLASS"" /></col>
        <col span=""1""><field bind=""level"" type=""number"" label=""LEVEL"" /></col>
        <col span=""1""><field bind=""hero_points"" type=""number"" label=""HERO PTS"" /></col>
      </grid>
    </header>

    <grid cols=""3"" gap=""12px"">
      <col gap=""8px"">
        <box title=""ABILITY SCORES"" shape=""parchment-box"">
          <grid cols=""2"" gap=""6px"">
            <ability-box bind=""strength"" label=""STR"" />
            <ability-box bind=""dexterity"" label=""DEX"" />
            <ability-box bind=""constitution"" label=""CON"" />
            <ability-box bind=""intelligence"" label=""INT"" />
            <ability-box bind=""wisdom"" label=""WIS"" />
            <ability-box bind=""charisma"" label=""CHA"" />
          </grid>
        </box>
        <box title=""PERCEPTION &amp; MOVEMENT"" shape=""parchment-box"">
          <field bind=""perception"" type=""number"" label=""Perception"" alignment=""center"" />
          <field bind=""speed"" type=""number"" label=""Speed (ft)"" alignment=""center"" />
          <field bind=""class_dc"" type=""number"" label=""Class DC"" alignment=""center"" />
          <field bind=""senses"" label=""Senses"" />
        </box>
      </col>

      <col gap=""8px"">
        <grid cols=""3"" gap=""6px"">
          <shield-stat bind=""ac"" label=""AC"" />
          <box title=""CURRENT HP"" shape=""parchment-box""><field bind=""hp"" type=""number"" token-bar=""true"" alignment=""center"" font-size=""20px"" font-weight=""800"" /></box>
          <box title=""MAX HP"" shape=""parchment-box""><field bind=""hp_max"" type=""number"" alignment=""center"" font-size=""18px"" font-weight=""800"" /></box>
        </grid>
        <grid cols=""3"" gap=""6px"">
          <box title=""FORTITUDE"" shape=""parchment-box""><field bind=""fortitude"" type=""number"" alignment=""center"" /></box>
          <box title=""REFLEX"" shape=""parchment-box""><field bind=""reflex"" type=""number"" alignment=""center"" /></box>
          <box title=""WILL"" shape=""parchment-box""><field bind=""will"" type=""number"" alignment=""center"" /></box>
        </grid>
        <grid cols=""2"" gap=""6px"">
          <box title=""DYING"" shape=""parchment-box""><circles bind=""dying"" count=""4"" label=""DYING"" /></box>
          <box title=""WOUNDED"" shape=""parchment-box""><circles bind=""wounded"" count=""3"" label=""WOUNDED"" /></box>
        </grid>
        <box title=""MELEE &amp; RANGED STRIKES"" shape=""parchment-box"">
          <table-rows bind=""strikes_table"" cols=""STRIKE,MOD,DAMAGE / TRAITS"" rows=""4"" />
        </box>
      </col>

      <col gap=""8px"">
        <box title=""SKILLS"" shape=""parchment-box"">
          <check-row bind=""pf_acrobatics"" label=""Acrobatics"" tag=""(DEX)"" formula=""mod(dexterity) + prof(pf_acrobatics)"" />
          <check-row bind=""pf_arcana"" label=""Arcana"" tag=""(INT)"" formula=""mod(intelligence) + prof(pf_arcana)"" />
          <check-row bind=""pf_athletics"" label=""Athletics"" tag=""(STR)"" formula=""mod(strength) + prof(pf_athletics)"" />
          <check-row bind=""pf_crafting"" label=""Crafting"" tag=""(INT)"" formula=""mod(intelligence) + prof(pf_crafting)"" />
          <check-row bind=""pf_deception"" label=""Deception"" tag=""(CHA)"" formula=""mod(charisma) + prof(pf_deception)"" />
          <check-row bind=""pf_diplomacy"" label=""Diplomacy"" tag=""(CHA)"" formula=""mod(charisma) + prof(pf_diplomacy)"" />
          <check-row bind=""pf_intimidation"" label=""Intimidation"" tag=""(CHA)"" formula=""mod(charisma) + prof(pf_intimidation)"" />
          <check-row bind=""pf_medicine"" label=""Medicine"" tag=""(WIS)"" formula=""mod(wisdom) + prof(pf_medicine)"" />
          <check-row bind=""pf_nature"" label=""Nature"" tag=""(WIS)"" formula=""mod(wisdom) + prof(pf_nature)"" />
          <check-row bind=""pf_occultism"" label=""Occultism"" tag=""(INT)"" formula=""mod(intelligence) + prof(pf_occultism)"" />
          <check-row bind=""pf_performance"" label=""Performance"" tag=""(CHA)"" formula=""mod(charisma) + prof(pf_performance)"" />
          <check-row bind=""pf_religion"" label=""Religion"" tag=""(WIS)"" formula=""mod(wisdom) + prof(pf_religion)"" />
          <check-row bind=""pf_society"" label=""Society"" tag=""(INT)"" formula=""mod(intelligence) + prof(pf_society)"" />
          <check-row bind=""pf_stealth"" label=""Stealth"" tag=""(DEX)"" formula=""mod(dexterity) + prof(pf_stealth)"" />
          <check-row bind=""pf_survival"" label=""Survival"" tag=""(WIS)"" formula=""mod(wisdom) + prof(pf_survival)"" />
          <check-row bind=""pf_thievery"" label=""Thievery"" tag=""(DEX)"" formula=""mod(dexterity) + prof(pf_thievery)"" />
        </box>
      </col>
    </grid>
  </page>

  <page title=""Page 2 · Feats &amp; Equipment"">
    <grid cols=""2"" gap=""12px"">
      <col gap=""8px"">
        <box title=""ANCESTRY &amp; CLASS FEATS"" shape=""parchment-box""><textarea bind=""feats_class"" rows=""7"" /></box>
        <box title=""SKILL &amp; GENERAL FEATS"" shape=""parchment-box""><textarea bind=""notes"" rows=""7"" /></box>
      </col>
      <col gap=""8px"">
        <box title=""INVENTORY &amp; COINAGE"" shape=""parchment-box"">
          <grid cols=""4"" gap=""6px"">
            <coin-slot bind=""cp"" label=""CP"" />
            <coin-slot bind=""sp"" label=""SP"" />
            <coin-slot bind=""gp"" label=""GP"" />
            <coin-slot bind=""pp"" label=""PP"" />
          </grid>
          <compendium-select bind=""equipment_ids"" source=""inventory_items"" multiple=""true"" label=""Items from Compendium"" />
          <textarea bind=""equipment"" rows=""9"" />
        </box>
      </col>
    </grid>
  </page>

  <page title=""Page 3 · Spellcasting"">
    <header border=""2px solid #5a1e18"" bg-color=""#fffdf9"" padding=""10px"" border-radius=""6px"">
      <grid cols=""4"" gap=""8px"">
        <field bind=""pf_tradition"" label=""TRADITION"" />
        <field bind=""pf_spell_attack"" label=""SPELL ATTACK"" alignment=""center"" />
        <field bind=""pf_spell_dc"" type=""number"" label=""SPELL DC"" alignment=""center"" />
        <field bind=""pf_focus_points"" type=""number"" label=""FOCUS POINTS"" alignment=""center"" />
      </grid>
    </header>
    <box title=""KNOWN / PREPARED SPELLS (COMPENDIUM)"" shape=""parchment-box"">
      <compendium-select bind=""known_spells"" source=""spells"" multiple=""true"" label=""Add spell"" />
    </box>
    <grid cols=""2"" gap=""10px"">
      <spell-group level=""0"" label=""CANTRIPS"" bind=""pf_spells_0"" lines=""6"" />
      <spell-group level=""1"" label=""RANK 1"" slots-bind=""pf_slots_1"" used-bind=""pf_used_1"" bind=""pf_spells_1"" lines=""6"" />
      <spell-group level=""2"" label=""RANK 2"" slots-bind=""pf_slots_2"" used-bind=""pf_used_2"" bind=""pf_spells_2"" lines=""6"" />
      <spell-group level=""3"" label=""RANK 3"" slots-bind=""pf_slots_3"" used-bind=""pf_used_3"" bind=""pf_spells_3"" lines=""6"" />
    </grid>
  </page>
</sheet>'
WHERE is_global = 1 AND name = 'Pathfinder 2e Standard Sheet';
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "template",
                table: "character_sheet_models");
        }
    }
}
