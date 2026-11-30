import React, { useState } from 'react';
import { Picker } from 'emoji-mart';
import 'emoji-mart/css/emoji-mart.css';

type GoalEmojiPickerProps = {
  icon?: string | null;
  onIconChange: (icon: string | null) => void;
};

/**
 * Lets a user add, change, or remove the emoji shown on a savings goal.
 *
 * Install the version used by the Forage task:
 *   npm install emoji-mart@3.0.1
 *
 * Example:
 *   <GoalEmojiPicker
 *     icon={goal.icon}
 *     onIconChange={(icon) => updateGoal({ ...goal, icon })}
 *   />
 */
const GoalEmojiPicker: React.FC<GoalEmojiPickerProps> = ({
  icon,
  onIconChange,
}) => {
  const [isPickerOpen, setIsPickerOpen] = useState(false);

  const handleEmojiSelect = (emoji: { native: string }) => {
    onIconChange(emoji.native);
    setIsPickerOpen(false);
  };

  const handleRemoveIcon = () => {
    onIconChange(null);
    setIsPickerOpen(false);
  };

  return (
    <div
      className="goal-emoji-picker"
      style={{ position: 'relative', display: 'inline-block' }}
      onClick={(event) => event.stopPropagation()}
    >
      <button
        type="button"
        aria-label={icon ? 'Change goal icon' : 'Add goal icon'}
        onClick={() => setIsPickerOpen((open) => !open)}
        style={{
          border: 0,
          background: 'transparent',
          cursor: 'pointer',
          fontSize: '2rem',
          minWidth: '3rem',
          minHeight: '3rem',
        }}
      >
        {icon || '＋'}
      </button>

      {icon && (
        <button
          type="button"
          aria-label="Remove goal icon"
          onClick={handleRemoveIcon}
          style={{
            display: 'block',
            border: 0,
            background: 'transparent',
            cursor: 'pointer',
            fontSize: '0.75rem',
          }}
        >
          Remove icon
        </button>
      )}

      {isPickerOpen && (
        <div
          style={{
            position: 'absolute',
            zIndex: 1000,
            top: '100%',
            left: 0,
          }}
        >
          <Picker
            onSelect={handleEmojiSelect}
            title="Choose a goal icon"
            emoji="dart"
            showPreview={false}
            showSkinTones={false}
          />
        </div>
      )}
    </div>
  );
};

export default GoalEmojiPicker;
