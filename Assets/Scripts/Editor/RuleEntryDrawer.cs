#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System;
using System.Linq;

[CustomPropertyDrawer(typeof(RuleEntry))]
public class RuleEntryDrawer : PropertyDrawer
{
    private const float ButtonWidth = 120f; // 드롭다운/제거 버튼 너비
    private const float Spacing = 5f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        // 기본 들여쓰기는 OnGUI 시작 시 적용되었으므로 여기서만 증가
        EditorGUI.indentLevel++;

        var conditionProp = property.FindPropertyRelative("condition");
        var actionProp = property.FindPropertyRelative("action");

        // 초기 위치 조정
        position.y += 2; 

        // 1. Condition 처리
        position = DrawRuleSection(position, conditionProp, typeof(ICondition), "Condition");

        // 2. Action 처리
        position = DrawRuleSection(position, actionProp, typeof(IAction), "Action");

        EditorGUI.indentLevel--;
        EditorGUI.EndProperty();
    }

    private Rect DrawRuleSection(Rect position, SerializedProperty prop, Type baseType, string labelText)
    {
        // 섹션 레이블 (Condition / Action)
        Rect labelRect = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
        EditorGUI.LabelField(labelRect, labelText);

        // 레이블 오른쪽의 사용 가능한 전체 영역
        Rect contentRect = new Rect(position.x + EditorGUIUtility.labelWidth, position.y, 
                                    position.width - EditorGUIUtility.labelWidth, EditorGUIUtility.singleLineHeight);
        
        // 현재 인덴트 레벨 저장
        int originalIndent = EditorGUI.indentLevel;

        // 구현체 유무에 따른 분기
        if (prop.managedReferenceValue != null)
        {
            // --- A. 구현체가 있을 때: 타입 이름 드롭다운 + Remove 버튼 + 내용 표시 ---
            
            // 1. 드롭다운 버튼 (현재 타입 표시)
            string currentTypeName = prop.managedReferenceValue.GetType().Name;
            Rect dropdownRect = new Rect(contentRect.x, contentRect.y, ButtonWidth, EditorGUIUtility.singleLineHeight);
            
            if (EditorGUI.DropdownButton(dropdownRect, new GUIContent(currentTypeName), FocusType.Keyboard))
            {
                ShowTypeSelectionMenu(prop, baseType);
            }

            // 2. Remove 버튼 (드롭다운 옆에 배치)
            Rect removeRect = new Rect(dropdownRect.xMax + Spacing, contentRect.y, ButtonWidth, EditorGUIUtility.singleLineHeight);
            if (GUI.Button(removeRect, "Remove"))
            {
                prop.serializedObject.Update();
                prop.managedReferenceValue = null;
                prop.serializedObject.ApplyModifiedProperties();
            }
            
            // 다음 줄로 이동 (버튼 줄 높이만큼)
            position.y += EditorGUIUtility.singleLineHeight + Spacing;

            // 3. 내용 표시 (다음 줄 전체 폭 사용)
            Rect contentDrawRect = new Rect(position.x, position.y, position.width, EditorGUI.GetPropertyHeight(prop, true));
            
            // 인덴트 조정: 배열 겹침 문제 완화 (RuleEntryDrawer의 인덴트보다 1 낮춰서 레이블 영역 확보)
            EditorGUI.indentLevel = originalIndent - 1; 
            
            EditorGUI.PropertyField(contentDrawRect, prop, true);
            
            // 높이 누적 (내용 필드의 실제 높이)
            position.y += EditorGUI.GetPropertyHeight(prop, true) + 8;
        }
        else
        {
            // --- B. 구현체가 없을 때: Add 드롭다운 버튼 표시 (레이블 옆) ---
            
            string buttonLabel = $"Add {baseType.Name}";
            
            // 1. 드롭다운 버튼
            Rect buttonRect = new Rect(contentRect.x, contentRect.y, contentRect.width, EditorGUIUtility.singleLineHeight);
            
            // 버튼을 그릴 때 인덴트 레벨을 0으로 설정하여 레이블 영역을 침범해 오른쪽으로 붙게 만듭니다.
            EditorGUI.indentLevel = 0; 

            if (EditorGUI.DropdownButton(buttonRect, new GUIContent(buttonLabel), FocusType.Keyboard))
            {
                 ShowTypeSelectionMenu(prop, baseType);
            }
            
            // 다음 줄로 이동
            position.y += EditorGUIUtility.singleLineHeight + 8;
        }

        // 인덴트 원상 복구 (다음 섹션 레이블을 위해)
        EditorGUI.indentLevel = originalIndent;
        position.y += Spacing; // 섹션 간 추가 간격
        
        return position;
    }

    void ShowTypeSelectionMenu(SerializedProperty prop, Type baseType)
    {
        var menu = new GenericMenu();
        var derivedTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .Where(t => baseType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract && t.IsSerializable);

        // 'None' 옵션 (제거)
        menu.AddItem(new GUIContent("None / Remove"), prop.managedReferenceValue == null, () =>
        {
            prop.serializedObject.Update();
            prop.managedReferenceValue = null;
            prop.serializedObject.ApplyModifiedProperties();
        });
        menu.AddSeparator("");
        
        foreach (var type in derivedTypes)
        {
            menu.AddItem(new GUIContent(type.Name), false, () =>
            {
                var instance = Activator.CreateInstance(type);
                prop.serializedObject.Update();
                prop.managedReferenceValue = instance;
                prop.serializedObject.ApplyModifiedProperties();
            });
        }

        if (!derivedTypes.Any())
            menu.AddDisabledItem(new GUIContent("No valid types found"));

        menu.ShowAsContext();
    }
    
    // GetPropertyHeight는 OnGUI의 모든 position.y 이동을 반영해야 합니다.
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var condition = property.FindPropertyRelative("condition");
        var action = property.FindPropertyRelative("action");
        const float Spacing = 5f;

        // 기본 높이: OnGUI의 초기 Spacing (2) + DrawRuleSection의 섹션 간 Spacing (5) * 2
        float height = 2f + Spacing * 2; 
        
        // --- Condition 섹션 높이 계산 ---
        // 1. "Condition" 레이블 줄 높이: singleLineHeight + Spacing
        height += EditorGUIUtility.singleLineHeight + Spacing; 

        if (condition.managedReferenceValue != null)
            // 2. 구현체 있을 때: (드롭다운/Remove 줄) + (내용 필드 높이) + (추가 간격 8)
            height += EditorGUIUtility.singleLineHeight + EditorGUI.GetPropertyHeight(condition, true) + 8; 
        else
            // 2. 구현체 없을 때: (Add 버튼 줄) + (추가 간격 8)
            height += EditorGUIUtility.singleLineHeight + 8; 

        // --- Action 섹션 높이 계산 ---
        // 1. "Action" 레이블 줄 높이: singleLineHeight + Spacing
        height += EditorGUIUtility.singleLineHeight + Spacing; 

        if (action.managedReferenceValue != null)
            // 2. 구현체 있을 때: (드롭다운/Remove 줄) + (내용 필드 높이) + (추가 간격 8)
            height += EditorGUIUtility.singleLineHeight + EditorGUI.GetPropertyHeight(action, true) + 8;
        else
            // 2. 구현체 없을 때: (Add 버튼 줄) + (추가 간격 8)
            height += EditorGUIUtility.singleLineHeight + 8;

        return height;
    }
}
#endif