using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedDnDAndPathfinderSystems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
-- ==========================================
-- 1. D&D 5e (Global Preset)
-- ==========================================

INSERT INTO character_sheet_models (name, definitions, created_by, is_global)
VALUES (
    'D&D 5e Standard Sheet',
    '[
        {""key"":""hp"",""label"":""Hit Points"",""type"":""resource_tracker"",""value"":10,""isArray"":false,""isTokenBar"":true},
        {""key"":""ac"",""label"":""Armor Class"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""level"",""label"":""Level"",""type"":""number"",""value"":1,""isArray"":false,""isTokenBar"":false},
        {""key"":""proficiency_bonus"",""label"":""Proficiency Bonus"",""type"":""number"",""value"":2,""isArray"":false,""isTokenBar"":false},
        {""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":30,""isArray"":false,""isTokenBar"":false},
        {""key"":""initiative"",""label"":""Initiative"",""type"":""number"",""value"":0,""isArray"":false,""isTokenBar"":false},
        {""key"":""strength"",""label"":""Strength"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""dexterity"",""label"":""Dexterity"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""constitution"",""label"":""Constitution"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""intelligence"",""label"":""Intelligence"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""wisdom"",""label"":""Wisdom"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""charisma"",""label"":""Charisma"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""known_spells"",""label"":""Known Spells"",""type"":""entity_reference"",""value"":[],""isArray"":true,""dataSource"":""spells"",""isTokenBar"":false},
        {""key"":""skills"",""label"":""Trained Skills"",""type"":""entity_reference"",""value"":[],""isArray"":true,""dataSource"":""skills"",""isTokenBar"":false},
        {""key"":""notes"",""label"":""Character Notes & Backstory"",""type"":""textarea"",""value"":"""",""isArray"":false,""isTokenBar"":false}
    ]',
    NULL,
    1
);
SET @dnd_sheet_id = LAST_INSERT_ID();

INSERT INTO currencies (name, created_by, is_global)
VALUES ('D&D 5e Coinage', NULL, 1);
SET @dnd_currency_id = LAST_INSERT_ID();

INSERT INTO currency_values (currency_id, name, conversion_rate) VALUES
    (@dnd_currency_id, 'Copper (CP)', 1),
    (@dnd_currency_id, 'Silver (SP)', 10),
    (@dnd_currency_id, 'Electrum (EP)', 50),
    (@dnd_currency_id, 'Gold (GP)', 100),
    (@dnd_currency_id, 'Platinum (PP)', 1000);

INSERT INTO class_groups (name, description, created_by, is_global)
VALUES ('D&D 5e Core Classes', 'Core character classes for Dungeons & Dragons 5th Edition.', NULL, 1);
SET @dnd_class_group_id = LAST_INSERT_ID();

INSERT INTO classes (name, about, definitions, class_group_id, created_by, is_global) VALUES
    ('Fighter', 'A master of martial combat, skilled with a variety of weapons and armor.', '[{""key"":""hit_die"",""label"":""Hit Die"",""type"":""string"",""value"":""d10""},{""key"":""primary_ability"",""label"":""Primary Ability"",""type"":""string"",""value"":""Strength or Dexterity""}]', @dnd_class_group_id, NULL, 1),
    ('Wizard', 'A scholarly magic-user capable of manipulating the structures of reality.', '[{""key"":""hit_die"",""label"":""Hit Die"",""type"":""string"",""value"":""d6""},{""key"":""primary_ability"",""label"":""Primary Ability"",""type"":""string"",""value"":""Intelligence""}]', @dnd_class_group_id, NULL, 1),
    ('Rogue', 'A scoundrel who uses stealth and trickery to overcome obstacles and enemies.', '[{""key"":""hit_die"",""label"":""Hit Die"",""type"":""string"",""value"":""d8""},{""key"":""primary_ability"",""label"":""Primary Ability"",""type"":""string"",""value"":""Dexterity""}]', @dnd_class_group_id, NULL, 1),
    ('Cleric', 'A priestly champion who wields divine magic in service of a higher power.', '[{""key"":""hit_die"",""label"":""Hit Die"",""type"":""string"",""value"":""d8""},{""key"":""primary_ability"",""label"":""Primary Ability"",""type"":""string"",""value"":""Wisdom""}]', @dnd_class_group_id, NULL, 1),
    ('Barbarian', 'A fierce warrior of primitive background who can enter a battle rage.', '[{""key"":""hit_die"",""label"":""Hit Die"",""type"":""string"",""value"":""d12""},{""key"":""primary_ability"",""label"":""Primary Ability"",""type"":""string"",""value"":""Strength""}]', @dnd_class_group_id, NULL, 1),
    ('Bard', 'An inspiring magician whose power echoes the music of creation.', '[{""key"":""hit_die"",""label"":""Hit Die"",""type"":""string"",""value"":""d8""},{""key"":""primary_ability"",""label"":""Primary Ability"",""type"":""string"",""value"":""Charisma""}]', @dnd_class_group_id, NULL, 1);

INSERT INTO race_groups (name, description, created_by, is_global)
VALUES ('D&D 5e Core Races', 'Core playable races for Dungeons & Dragons 5th Edition.', NULL, 1);
SET @dnd_race_group_id = LAST_INSERT_ID();

INSERT INTO races (name, about, modifiers, race_group_id, created_by, is_global) VALUES
    ('Human', 'Versatile and ambitious, humans are the most adaptable of the common races.', '[{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":30},{""key"":""ability_bonus"",""label"":""Ability Bonus"",""type"":""string"",""value"":""+1 to all abilities""}]', @dnd_race_group_id, NULL, 1),
    ('Elf', 'A magical people of otherworldly grace, living in the world but not entirely part of it.', '[{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":30},{""key"":""dexterity_bonus"",""label"":""Dexterity Bonus"",""type"":""number"",""value"":2},{""key"":""darkvision"",""label"":""Darkvision (ft)"",""type"":""number"",""value"":60}]', @dnd_race_group_id, NULL, 1),
    ('Dwarf', 'Bold and hardy, dwarves are known as skilled warriors, miners, and workers of stone and metal.', '[{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25},{""key"":""constitution_bonus"",""label"":""Constitution Bonus"",""type"":""number"",""value"":2},{""key"":""darkvision"",""label"":""Darkvision (ft)"",""type"":""number"",""value"":60}]', @dnd_race_group_id, NULL, 1),
    ('Halfling', 'Diminutive, resourceful, and lucky folk who value home and comfort.', '[{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25},{""key"":""dexterity_bonus"",""label"":""Dexterity Bonus"",""type"":""number"",""value"":2}]', @dnd_race_group_id, NULL, 1),
    ('Dragonborn', 'Proud warriors born of dragons, combining the best attributes of dragons and humanoids.', '[{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":30},{""key"":""strength_bonus"",""label"":""Strength Bonus"",""type"":""number"",""value"":2},{""key"":""charisma_bonus"",""label"":""Charisma Bonus"",""type"":""number"",""value"":1}]', @dnd_race_group_id, NULL, 1),
    ('Tiefling', 'Heirs to an infernal bloodline, tieflings have horns, tails, and innate arcane power.', '[{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":30},{""key"":""charisma_bonus"",""label"":""Charisma Bonus"",""type"":""number"",""value"":2},{""key"":""darkvision"",""label"":""Darkvision (ft)"",""type"":""number"",""value"":60}]', @dnd_race_group_id, NULL, 1);

INSERT INTO item_groups (name, description, created_by, is_global)
VALUES ('D&D 5e Core Equipment', 'Standard weapons, armor, and adventuring gear for D&D 5e.', NULL, 1);
SET @dnd_item_group_id = LAST_INSERT_ID();

INSERT INTO items (name, description, definitions, item_group_id, created_by, is_global) VALUES
    ('Longsword', 'A classic versatile martial melee weapon.', '[{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""1d8 slashing (1d10 versatile)""},{""key"":""cost"",""label"":""Cost"",""type"":""string"",""value"":""15 gp""}]', @dnd_item_group_id, NULL, 1),
    ('Shortbow', 'A compact ranged weapon favored by scouts and rogues.', '[{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""1d6 piercing""},{""key"":""range"",""label"":""Range"",""type"":""string"",""value"":""80/320 ft""},{""key"":""cost"",""label"":""Cost"",""type"":""string"",""value"":""25 gp""}]', @dnd_item_group_id, NULL, 1),
    ('Chain Mail', 'Interlocking metal rings providing solid heavy protection.', '[{""key"":""ac"",""label"":""Armor Class"",""type"":""number"",""value"":16},{""key"":""cost"",""label"":""Cost"",""type"":""string"",""value"":""75 gp""}]', @dnd_item_group_id, NULL, 1),
    ('Leather Armor', 'Flexible boiled leather armor.', '[{""key"":""ac"",""label"":""Base AC"",""type"":""string"",""value"":""11 + DEX""},{""key"":""cost"",""label"":""Cost"",""type"":""string"",""value"":""10 gp""}]', @dnd_item_group_id, NULL, 1),
    ('Shield', 'A wooden or metal shield carried in one hand.', '[{""key"":""ac_bonus"",""label"":""AC Bonus"",""type"":""number"",""value"":2},{""key"":""cost"",""label"":""Cost"",""type"":""string"",""value"":""10 gp""}]', @dnd_item_group_id, NULL, 1),
    ('Potion of Healing', 'A vial of red liquid that glimmers when agitated.', '[{""key"":""healing"",""label"":""Healing"",""type"":""string"",""value"":""2d4 + 2 HP""},{""key"":""cost"",""label"":""Cost"",""type"":""string"",""value"":""50 gp""}]', @dnd_item_group_id, NULL, 1);

INSERT INTO spell_groups (name, description, created_by, is_global)
VALUES ('D&D 5e Core Spells', 'Iconic spells from the D&D 5e SRD.', NULL, 1);
SET @dnd_spell_group_id = LAST_INSERT_ID();

INSERT INTO spells (name, about, effect, spell_group_id, created_by, is_global) VALUES
    ('Fireball', 'A bright streak flashes from your pointing finger and blossoms with a low roar into an explosion of flame.', '[{""key"":""level"",""label"":""Spell Level"",""type"":""number"",""value"":3},{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""8d6 fire (20-ft radius)""}]', @dnd_spell_group_id, NULL, 1),
    ('Magic Missile', 'You create three glowing darts of magical force that hit unerringly.', '[{""key"":""level"",""label"":""Spell Level"",""type"":""number"",""value"":1},{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""3 x (1d4 + 1) force""}]', @dnd_spell_group_id, NULL, 1),
    ('Cure Wounds', 'A creature you touch regains a number of hit points.', '[{""key"":""level"",""label"":""Spell Level"",""type"":""number"",""value"":1},{""key"":""healing"",""label"":""Healing"",""type"":""string"",""value"":""1d8 + spellcasting mod""}]', @dnd_spell_group_id, NULL, 1),
    ('Shield', 'An invisible barrier of magical force appears and protects you.', '[{""key"":""level"",""label"":""Spell Level"",""type"":""number"",""value"":1},{""key"":""ac_bonus"",""label"":""AC Bonus"",""type"":""number"",""value"":5}]', @dnd_spell_group_id, NULL, 1),
    ('Mage Hand', 'A spectral, floating hand appears at a point you choose within range.', '[{""key"":""level"",""label"":""Spell Level"",""type"":""number"",""value"":0},{""key"":""range"",""label"":""Range"",""type"":""string"",""value"":""30 ft""}]', @dnd_spell_group_id, NULL, 1);

INSERT INTO skill_groups (name, description, created_by, is_global)
VALUES ('D&D 5e Core Skills', 'Standard ability skills for D&D 5e.', NULL, 1);
SET @dnd_skill_group_id = LAST_INSERT_ID();

INSERT INTO skills (name, about, effect, skill_group_id, created_by, is_global) VALUES
    ('Athletics', 'Covers difficult situations encountered while climbing, jumping, or swimming.', '[{""key"":""ability"",""label"":""Ability"",""type"":""string"",""value"":""Strength""}]', @dnd_skill_group_id, NULL, 1),
    ('Stealth', 'Conceal yourself from enemies, slink past guards, or slip away unnoticed.', '[{""key"":""ability"",""label"":""Ability"",""type"":""string"",""value"":""Dexterity""}]', @dnd_skill_group_id, NULL, 1),
    ('Perception', 'Spot, hear, or otherwise detect the presence of something.', '[{""key"":""ability"",""label"":""Ability"",""type"":""string"",""value"":""Wisdom""}]', @dnd_skill_group_id, NULL, 1),
    ('Arcana', 'Recall lore about spells, magic items, eldritch symbols, and planes of existence.', '[{""key"":""ability"",""label"":""Ability"",""type"":""string"",""value"":""Intelligence""}]', @dnd_skill_group_id, NULL, 1),
    ('Persuasion', 'Influence someone or a group of people with tact, social graces, or good nature.', '[{""key"":""ability"",""label"":""Ability"",""type"":""string"",""value"":""Charisma""}]', @dnd_skill_group_id, NULL, 1),
    ('Investigation', 'Look around for clues and make deductions based on those clues.', '[{""key"":""ability"",""label"":""Ability"",""type"":""string"",""value"":""Intelligence""}]', @dnd_skill_group_id, NULL, 1);

INSERT INTO systems (name, created_by, is_global, character_sheet_model_id, currency_id, classes_id, skill_tree_id)
VALUES ('D&D 5e', NULL, 1, @dnd_sheet_id, @dnd_currency_id, @dnd_class_group_id, NULL);
SET @dnd_system_id = LAST_INSERT_ID();

INSERT INTO SystemRaceGroups (SystemId, RaceGroupId) VALUES (@dnd_system_id, @dnd_race_group_id);
INSERT INTO SystemItemGroups (SystemId, ItemGroupId) VALUES (@dnd_system_id, @dnd_item_group_id);
INSERT INTO SystemSpellGroups (SystemId, SpellGroupId) VALUES (@dnd_system_id, @dnd_spell_group_id);
INSERT INTO SystemSkillGroups (SystemId, SkillGroupId) VALUES (@dnd_system_id, @dnd_skill_group_id);


-- ==========================================
-- 2. Pathfinder 2e (Global Preset)
-- ==========================================

INSERT INTO character_sheet_models (name, definitions, created_by, is_global)
VALUES (
    'Pathfinder 2e Standard Sheet',
    '[
        {""key"":""hp"",""label"":""Hit Points"",""type"":""resource_tracker"",""value"":16,""isArray"":false,""isTokenBar"":true},
        {""key"":""ac"",""label"":""Armor Class"",""type"":""number"",""value"":15,""isArray"":false,""isTokenBar"":false},
        {""key"":""level"",""label"":""Level"",""type"":""number"",""value"":1,""isArray"":false,""isTokenBar"":false},
        {""key"":""hero_points"",""label"":""Hero Points"",""type"":""number"",""value"":1,""isArray"":false,""isTokenBar"":false},
        {""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25,""isArray"":false,""isTokenBar"":false},
        {""key"":""perception"",""label"":""Perception"",""type"":""number"",""value"":3,""isArray"":false,""isTokenBar"":false},
        {""key"":""fortitude"",""label"":""Fortitude Save"",""type"":""number"",""value"":3,""isArray"":false,""isTokenBar"":false},
        {""key"":""reflex"",""label"":""Reflex Save"",""type"":""number"",""value"":3,""isArray"":false,""isTokenBar"":false},
        {""key"":""will"",""label"":""Will Save"",""type"":""number"",""value"":3,""isArray"":false,""isTokenBar"":false},
        {""key"":""strength"",""label"":""Strength"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""dexterity"",""label"":""Dexterity"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""constitution"",""label"":""Constitution"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""intelligence"",""label"":""Intelligence"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""wisdom"",""label"":""Wisdom"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""charisma"",""label"":""Charisma"",""type"":""number"",""value"":10,""isArray"":false,""isTokenBar"":false},
        {""key"":""known_spells"",""label"":""Prepared / Known Spells"",""type"":""entity_reference"",""value"":[],""isArray"":true,""dataSource"":""spells"",""isTokenBar"":false},
        {""key"":""skills"",""label"":""Trained Skills"",""type"":""entity_reference"",""value"":[],""isArray"":true,""dataSource"":""skills"",""isTokenBar"":false},
        {""key"":""notes"",""label"":""Feats & Notes"",""type"":""textarea"",""value"":"""",""isArray"":false,""isTokenBar"":false}
    ]',
    NULL,
    1
);
SET @pf2_sheet_id = LAST_INSERT_ID();

INSERT INTO currencies (name, created_by, is_global)
VALUES ('Pathfinder 2e Coinage', NULL, 1);
SET @pf2_currency_id = LAST_INSERT_ID();

INSERT INTO currency_values (currency_id, name, conversion_rate) VALUES
    (@pf2_currency_id, 'Copper Piece (cp)', 1),
    (@pf2_currency_id, 'Silver Piece (sp)', 10),
    (@pf2_currency_id, 'Gold Piece (gp)', 100),
    (@pf2_currency_id, 'Platinum Piece (pp)', 1000);

INSERT INTO class_groups (name, description, created_by, is_global)
VALUES ('Pathfinder 2e Core Classes', 'Core character classes for Pathfinder Second Edition.', NULL, 1);
SET @pf2_class_group_id = LAST_INSERT_ID();

INSERT INTO classes (name, about, definitions, class_group_id, created_by, is_global) VALUES
    ('Fighter', 'Fighting for honor, greed, loyalty, or simply the thrill of battle, you are an undisputed master of weaponry.', '[{""key"":""hp_per_level"",""label"":""HP per Level"",""type"":""number"",""value"":10},{""key"":""key_attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Strength or Dexterity""}]', @pf2_class_group_id, NULL, 1),
    ('Wizard', 'You are an eternal student of the arcane secrets of the universe, using your mastery of magic to cast powerful spells.', '[{""key"":""hp_per_level"",""label"":""HP per Level"",""type"":""number"",""value"":6},{""key"":""key_attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Intelligence""}]', @pf2_class_group_id, NULL, 1),
    ('Rogue', 'You are skilled and opportunistic, using your wits and quick reflexes to strike where it hurts most.', '[{""key"":""hp_per_level"",""label"":""HP per Level"",""type"":""number"",""value"":8},{""key"":""key_attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Dexterity""}]', @pf2_class_group_id, NULL, 1),
    ('Cleric', 'Deities work their will upon the world in infinite ways, and you serve as one of their most stalwart mortal instruments.', '[{""key"":""hp_per_level"",""label"":""HP per Level"",""type"":""number"",""value"":8},{""key"":""key_attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Wisdom""}]', @pf2_class_group_id, NULL, 1),
    ('Ranger', 'Some rangers believe civilization wears down the soul, while others hunt dangerous monsters in the wild.', '[{""key"":""hp_per_level"",""label"":""HP per Level"",""type"":""number"",""value"":10},{""key"":""key_attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Strength or Dexterity""}]', @pf2_class_group_id, NULL, 1),
    ('Champion', 'You are an emissary of a deity, a devoted servant who has taken up a weighty mantle of sacred duty.', '[{""key"":""hp_per_level"",""label"":""HP per Level"",""type"":""number"",""value"":10},{""key"":""key_attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Strength or Dexterity""}]', @pf2_class_group_id, NULL, 1);

INSERT INTO race_groups (name, description, created_by, is_global)
VALUES ('Pathfinder 2e Core Ancestries', 'Core playable ancestries for Pathfinder Second Edition.', NULL, 1);
SET @pf2_race_group_id = LAST_INSERT_ID();

INSERT INTO races (name, about, modifiers, race_group_id, created_by, is_global) VALUES
    ('Human', 'As unpredictable and varied as any of Golarion''s peoples, humans have exceptional drive and the capacity to endure.', '[{""key"":""hp"",""label"":""Ancestry HP"",""type"":""number"",""value"":8},{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25},{""key"":""size"",""label"":""Size"",""type"":""string"",""value"":""Medium""}]', @pf2_race_group_id, NULL, 1),
    ('Elf', 'As an ancient people, elves have seen great change and have the perspective that can come only from watching the arc of history.', '[{""key"":""hp"",""label"":""Ancestry HP"",""type"":""number"",""value"":6},{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":30},{""key"":""size"",""label"":""Size"",""type"":""string"",""value"":""Medium""}]', @pf2_race_group_id, NULL, 1),
    ('Dwarf', 'Dwarves have a well-earned reputation as a stoic and stern people, ensconced within citadels carved from solid rock.', '[{""key"":""hp"",""label"":""Ancestry HP"",""type"":""number"",""value"":10},{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":20},{""key"":""size"",""label"":""Size"",""type"":""string"",""value"":""Medium""}]', @pf2_race_group_id, NULL, 1),
    ('Gnome', 'Long ago, early gnome ancestors emigrated from the First World, realm of the fey.', '[{""key"":""hp"",""label"":""Ancestry HP"",""type"":""number"",""value"":8},{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25},{""key"":""size"",""label"":""Size"",""type"":""string"",""value"":""Small""}]', @pf2_race_group_id, NULL, 1),
    ('Goblin', 'The convoluted histories other people cling to don''t interest goblins, who live in the moment.', '[{""key"":""hp"",""label"":""Ancestry HP"",""type"":""number"",""value"":6},{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25},{""key"":""size"",""label"":""Size"",""type"":""string"",""value"":""Small""}]', @pf2_race_group_id, NULL, 1),
    ('Leshy', 'Guardians of nature, leshies are immortal spirits of nature temporarily granted a physical form.', '[{""key"":""hp"",""label"":""Ancestry HP"",""type"":""number"",""value"":8},{""key"":""speed"",""label"":""Speed (ft)"",""type"":""number"",""value"":25},{""key"":""size"",""label"":""Size"",""type"":""string"",""value"":""Small""}]', @pf2_race_group_id, NULL, 1);

INSERT INTO item_groups (name, description, created_by, is_global)
VALUES ('Pathfinder 2e Core Equipment', 'Standard weapons, armor, and adventuring gear for Pathfinder 2e.', NULL, 1);
SET @pf2_item_group_id = LAST_INSERT_ID();

INSERT INTO items (name, description, definitions, item_group_id, created_by, is_global) VALUES
    ('Longsword', 'Longswords can be one-edged or two-edged swords with a heavy blade.', '[{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""1d8 slashing (Versatile P)""},{""key"":""price"",""label"":""Price"",""type"":""string"",""value"":""1 gp""}]', @pf2_item_group_id, NULL, 1),
    ('Composite Shortbow', 'This bow is made from horn, wood, and sinew laminated together to increase power.', '[{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""1d6 piercing (Deadly d10)""},{""key"":""range"",""label"":""Range"",""type"":""string"",""value"":""60 ft""},{""key"":""price"",""label"":""Price"",""type"":""string"",""value"":""14 gp""}]', @pf2_item_group_id, NULL, 1),
    ('Half Plate', 'Half plate consists of most of the upper body plates used in full plate, with lighter armor on the legs.', '[{""key"":""ac_bonus"",""label"":""AC Bonus"",""type"":""number"",""value"":5},{""key"":""dex_cap"",""label"":""Dex Cap"",""type"":""number"",""value"":1},{""key"":""price"",""label"":""Price"",""type"":""string"",""value"":""18 gp""}]', @pf2_item_group_id, NULL, 1),
    ('Studded Leather', 'This leather armor is reinforced with metal studs and strips.', '[{""key"":""ac_bonus"",""label"":""AC Bonus"",""type"":""number"",""value"":2},{""key"":""dex_cap"",""label"":""Dex Cap"",""type"":""number"",""value"":3},{""key"":""price"",""label"":""Price"",""type"":""string"",""value"":""3 gp""}]', @pf2_item_group_id, NULL, 1),
    ('Steel Shield', 'Like wooden shields, steel shields come in a variety of shapes and sizes.', '[{""key"":""ac_bonus"",""label"":""Circumstance AC (Raised)"",""type"":""number"",""value"":2},{""key"":""hardness"",""label"":""Hardness"",""type"":""number"",""value"":5},{""key"":""price"",""label"":""Price"",""type"":""string"",""value"":""2 gp""}]', @pf2_item_group_id, NULL, 1),
    ('Minor Healing Potion', 'A healing potion is a vial of a ruby-red liquid that imparts a tingling sensation as the drinker''s wounds heal.', '[{""key"":""healing"",""label"":""Healing"",""type"":""string"",""value"":""1d8 HP""},{""key"":""price"",""label"":""Price"",""type"":""string"",""value"":""4 gp""}]', @pf2_item_group_id, NULL, 1);

INSERT INTO spell_groups (name, description, created_by, is_global)
VALUES ('Pathfinder 2e Core Spells', 'Core spells for Pathfinder Second Edition.', NULL, 1);
SET @pf2_spell_group_id = LAST_INSERT_ID();

INSERT INTO spells (name, about, effect, spell_group_id, created_by, is_global) VALUES
    ('Fireball', 'A roaring blast of fire appears at a spot you designate, dealing 6d6 fire damage in a 20-foot burst.', '[{""key"":""rank"",""label"":""Spell Rank"",""type"":""number"",""value"":3},{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""6d6 fire (Basic Reflex)""}]', @pf2_spell_group_id, NULL, 1),
    ('Force Barrage', 'You fire a shard of solidified magic toward a creature that you can see.', '[{""key"":""rank"",""label"":""Spell Rank"",""type"":""number"",""value"":1},{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""1d4 + 1 force per action (1-3 actions)""}]', @pf2_spell_group_id, NULL, 1),
    ('Heal', 'You channel positive energy to heal the living or damage the undead.', '[{""key"":""rank"",""label"":""Spell Rank"",""type"":""number"",""value"":1},{""key"":""healing"",""label"":""Healing"",""type"":""string"",""value"":""1d8 HP (1-3 actions)""}]', @pf2_spell_group_id, NULL, 1),
    ('Shield', 'You raise a magical shield of force, gaining a +1 circumstance bonus to AC until the start of your next turn.', '[{""key"":""rank"",""label"":""Spell Rank"",""type"":""number"",""value"":0},{""key"":""ac_bonus"",""label"":""AC Bonus"",""type"":""number"",""value"":1}]', @pf2_spell_group_id, NULL, 1),
    ('Electric Arc', 'An arc of lightning leaps from one target to another.', '[{""key"":""rank"",""label"":""Spell Rank"",""type"":""number"",""value"":0},{""key"":""damage"",""label"":""Damage"",""type"":""string"",""value"":""2d4 electricity (Basic Reflex)""}]', @pf2_spell_group_id, NULL, 1);

INSERT INTO skill_groups (name, description, created_by, is_global)
VALUES ('Pathfinder 2e Core Skills', 'Core proficiency skills for Pathfinder Second Edition.', NULL, 1);
SET @pf2_skill_group_id = LAST_INSERT_ID();

INSERT INTO skills (name, about, effect, skill_group_id, created_by, is_global) VALUES
    ('Athletics', 'Athletics allows you to perform deeds of physical prowess.', '[{""key"":""attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Strength""}]', @pf2_skill_group_id, NULL, 1),
    ('Stealth', 'You are skilled at avoiding detection, allowing you to slip past foes, hide, or conceal an item.', '[{""key"":""attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Dexterity""}]', @pf2_skill_group_id, NULL, 1),
    ('Acrobatics', 'Acrobatics measures your ability to perform tasks requiring coordination and grace.', '[{""key"":""attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Dexterity""}]', @pf2_skill_group_id, NULL, 1),
    ('Arcana', 'Arcana measures how much you know about arcane magic and creatures.', '[{""key"":""attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Intelligence""}]', @pf2_skill_group_id, NULL, 1),
    ('Diplomacy', 'You influence others through negotiation and flattery.', '[{""key"":""attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Charisma""}]', @pf2_skill_group_id, NULL, 1),
    ('Medicine', 'You can patch up wounds and help people recover from diseases and poisons.', '[{""key"":""attribute"",""label"":""Key Attribute"",""type"":""string"",""value"":""Wisdom""}]', @pf2_skill_group_id, NULL, 1);

INSERT INTO systems (name, created_by, is_global, character_sheet_model_id, currency_id, classes_id, skill_tree_id)
VALUES ('Pathfinder 2e', NULL, 1, @pf2_sheet_id, @pf2_currency_id, @pf2_class_group_id, NULL);
SET @pf2_system_id = LAST_INSERT_ID();

INSERT INTO SystemRaceGroups (SystemId, RaceGroupId) VALUES (@pf2_system_id, @pf2_race_group_id);
INSERT INTO SystemItemGroups (SystemId, ItemGroupId) VALUES (@pf2_system_id, @pf2_item_group_id);
INSERT INTO SystemSpellGroups (SystemId, SpellGroupId) VALUES (@pf2_system_id, @pf2_spell_group_id);
INSERT INTO SystemSkillGroups (SystemId, SkillGroupId) VALUES (@pf2_system_id, @pf2_skill_group_id);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DELETE FROM systems WHERE is_global = 1 AND name IN ('D&D 5e', 'Pathfinder 2e');
DELETE FROM skills WHERE is_global = 1;
DELETE FROM skill_groups WHERE is_global = 1;
DELETE FROM spells WHERE is_global = 1;
DELETE FROM spell_groups WHERE is_global = 1;
DELETE FROM items WHERE is_global = 1;
DELETE FROM item_groups WHERE is_global = 1;
DELETE FROM races WHERE is_global = 1;
DELETE FROM race_groups WHERE is_global = 1;
DELETE FROM classes WHERE is_global = 1;
DELETE FROM class_groups WHERE is_global = 1;
DELETE FROM currencies WHERE is_global = 1;
DELETE FROM character_sheet_models WHERE is_global = 1;
");
        }
    }
}
